using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Shift.Core.Models;
using Shift.Core.Services;
using Shift.Data.Entities;

namespace Shift.Data.Services;

public class PaymentService : IPaymentService
{
    private readonly AppDbContext _context;
    private readonly INumberSeriesService _numberSeriesService;

    public PaymentService(AppDbContext context, INumberSeriesService numberSeriesService)
    {
        _context = context;
        _numberSeriesService = numberSeriesService;
    }

    public async Task<List<OutstandingDocumentModel>> GetOutstandingDocumentsAsync(Guid businessId, Guid partyId)
    {
        var result = new List<OutstandingDocumentModel>();

        // Get Purchases (Confirmed only)
        var purchases = await _context.Purchases
            .Where(p => p.BusinessId == businessId && p.PartyId == partyId && p.Status == DocumentStatus.Confirmed)
            .ToListAsync();
            
        // Get Sales (Confirmed only)
        var sales = await _context.Sales
            .Where(s => s.BusinessId == businessId && s.PartyId == partyId && s.Status == DocumentStatus.Confirmed)
            .ToListAsync();

        var documentIds = purchases.Select(p => p.Id).Concat(sales.Select(s => s.Id)).ToList();
        
        // Sum previous allocations
        var allocations = await _context.PaymentAllocations
            .Where(a => documentIds.Contains(a.DocumentId))
            .GroupBy(a => a.DocumentId)
            .Select(g => new { DocumentId = g.Key, TotalAllocated = g.Sum(x => x.AmountApplied) })
            .ToDictionaryAsync(x => x.DocumentId, x => x.TotalAllocated);

        foreach (var p in purchases)
        {
            var allocated = allocations.GetValueOrDefault(p.Id, 0);
            if (p.TotalAmount - allocated > 0)
            {
                result.Add(new OutstandingDocumentModel
                {
                    DocumentId = p.Id,
                    Type = DocumentType.Purchase,
                    Number = p.Number ?? "N/A",
                    Date = p.Date,
                    TotalAmount = p.TotalAmount,
                    PreviouslyAllocated = allocated
                });
            }
        }
        
        foreach (var s in sales)
        {
            var allocated = allocations.GetValueOrDefault(s.Id, 0);
            if (s.TotalAmount - allocated > 0)
            {
                result.Add(new OutstandingDocumentModel
                {
                    DocumentId = s.Id,
                    Type = DocumentType.Sale,
                    Number = s.Number ?? "N/A",
                    Date = s.Date,
                    TotalAmount = s.TotalAmount,
                    PreviouslyAllocated = allocated
                });
            }
        }

        return result.OrderBy(r => r.Date).ToList();
    }

    public async Task<List<MoneyAccountModel>> GetMoneyAccountsAsync(Guid businessId)
    {
        // Check if any exist, if not, create default
        if (!await _context.MoneyAccounts.AnyAsync(m => m.BusinessId == businessId))
        {
            _context.MoneyAccounts.Add(new MoneyAccount { Id = Guid.NewGuid(), BusinessId = businessId, Name = "Main Cash", Type = "Cash" });
            await _context.SaveChangesAsync();
        }

        var accounts = await _context.MoneyAccounts.Where(m => m.BusinessId == businessId).ToListAsync();
        var balances = await _context.MoneyLedgers
            .Where(l => l.BusinessId == businessId)
            .GroupBy(l => l.MoneyAccountId)
            .Select(g => new { MoneyAccountId = g.Key, Balance = g.Sum(x => x.Amount) })
            .ToDictionaryAsync(x => x.MoneyAccountId, x => x.Balance);

        return accounts.Select(a => new MoneyAccountModel
        {
            Id = a.Id,
            Name = a.Name,
            Type = a.Type,
            RunningBalance = balances.GetValueOrDefault(a.Id, 0)
        }).ToList();
    }

    public async Task SavePaymentAsync(Guid businessId, Guid partyId, Guid moneyAccountId, DocumentType type, DateTimeOffset date, List<OutstandingDocumentModel> allocations)
    {
        var allocationsToSave = allocations.Where(a => a.IsSelected && a.AmountToAllocate > 0).ToList();
        if (!allocationsToSave.Any()) return;
        
        decimal totalAmount = allocationsToSave.Sum(a => (decimal)a.AmountToAllocate);

        var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

            // Double check outstanding limits
            var docIds = allocationsToSave.Select(a => a.DocumentId).ToList();
            var existingAllocations = await _context.PaymentAllocations
                .Where(pa => docIds.Contains(pa.DocumentId))
                .GroupBy(pa => pa.DocumentId)
                .Select(g => new { DocumentId = g.Key, TotalAllocated = g.Sum(x => x.AmountApplied) })
                .ToDictionaryAsync(x => x.DocumentId, x => x.TotalAllocated);

            var purchases = await _context.Purchases.Where(p => docIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id);
            var sales = await _context.Sales.Where(s => docIds.Contains(s.Id)).ToDictionaryAsync(s => s.Id);

            foreach (var alloc in allocationsToSave)
            {
                var prevAlloc = existingAllocations.GetValueOrDefault(alloc.DocumentId, 0);
                decimal docTotal = 0;
                
                if (purchases.TryGetValue(alloc.DocumentId, out var p)) docTotal = p.TotalAmount;
                else if (sales.TryGetValue(alloc.DocumentId, out var s)) docTotal = s.TotalAmount;
                
                if (prevAlloc + (decimal)alloc.AmountToAllocate > docTotal)
                {
                    throw new InvalidOperationException($"Cannot allocate more than remaining balance for document {alloc.Number}.");
                }
            }

            var paymentId = Guid.NewGuid();
            var number = await _numberSeriesService.GetNextNumberAsync(businessId, type);

            var payment = new Payment
            {
                Id = paymentId,
                BusinessId = businessId,
                PartyId = partyId,
                MoneyAccountId = moneyAccountId,
                Date = date,
                Type = type,
                Number = number,
                TotalAmount = totalAmount
            };
            
            _context.Payments.Add(payment);

            foreach (var alloc in allocationsToSave)
            {
                _context.PaymentAllocations.Add(new PaymentAllocation
                {
                    Id = Guid.NewGuid(),
                    PaymentId = paymentId,
                    DocumentId = alloc.DocumentId,
                    AmountApplied = (decimal)alloc.AmountToAllocate
                });
            }

            // Ledger logic
            // Payment (paying supplier): PartyLedger negative, MoneyLedger negative
            // Receipt (receiving from customer): PartyLedger positive, MoneyLedger positive
            decimal ledgerAmount = type == DocumentType.Payment ? -totalAmount : totalAmount;

            _context.PartyLedgers.Add(new PartyLedger
            {
                Id = Guid.NewGuid(),
                BusinessId = businessId,
                PartyId = partyId,
                DocumentId = paymentId,
                Date = date,
                Amount = ledgerAmount
            });

            _context.MoneyLedgers.Add(new MoneyLedger
            {
                Id = Guid.NewGuid(),
                BusinessId = businessId,
                MoneyAccountId = moneyAccountId,
                DocumentId = paymentId,
                Date = date,
                Amount = ledgerAmount
            });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        });
    }
}
