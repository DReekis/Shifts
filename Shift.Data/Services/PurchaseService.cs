using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Shift.Core.Models;
using Shift.Core.Services;
using Shift.Data.Entities;

namespace Shift.Data.Services;

public class PurchaseService : IPurchaseService
{
    private readonly AppDbContext _context;
    private readonly INumberSeriesService _numberSeriesService;

    public PurchaseService(AppDbContext context, INumberSeriesService numberSeriesService)
    {
        _context = context;
        _numberSeriesService = numberSeriesService;
    }

    public async Task<List<PurchaseModel>> GetPurchasesAsync(Guid businessId)
    {
        var entities = await _context.Purchases
            .Where(p => p.BusinessId == businessId)
            .OrderByDescending(p => p.Date)
            .ToListAsync();
            
        return entities.Select(e => new PurchaseModel
        {
            Id = e.Id,
            BusinessId = e.BusinessId,
            PartyId = e.PartyId,
            Date = e.Date,
            Number = e.Number,
            Status = e.Status
        }).ToList();
    }

    public async Task<PurchaseModel?> GetPurchaseByIdAsync(Guid id)
    {
        var entity = await _context.Purchases
            .Include(p => p.Lines)
            .FirstOrDefaultAsync(p => p.Id == id);
            
        if (entity == null) return null;
        
        var model = new PurchaseModel
        {
            Id = entity.Id,
            BusinessId = entity.BusinessId,
            PartyId = entity.PartyId,
            Date = entity.Date,
            Number = entity.Number,
            Status = entity.Status
        };
        
        foreach (var l in entity.Lines)
        {
            model.Lines.Add(new TransactionLineModel
            {
                Id = l.Id,
                ItemId = l.ItemId,
                Quantity = (double)l.Quantity,
                UnitName = l.UnitName,
                Rate = (double)l.Rate
            });
        }
        
        return model;
    }

    public async Task<PurchaseModel> SaveDraftAsync(PurchaseModel model)
    {
        Purchase? entity = await _context.Purchases
            .Include(p => p.Lines)
            .FirstOrDefaultAsync(p => p.Id == model.Id);

        if (entity == null)
        {
            entity = new Purchase
            {
                Id = model.Id,
                BusinessId = model.BusinessId,
                PartyId = model.PartyId,
                Date = model.Date,
                Status = DocumentStatus.Draft,
                Number = null
            };
            _context.Purchases.Add(entity);
        }
        else
        {
            if (entity.Status != DocumentStatus.Draft)
                throw new InvalidOperationException("Cannot edit a confirmed purchase.");
                
            entity.PartyId = model.PartyId;
            entity.Date = model.Date;
            _context.PurchaseLines.RemoveRange(entity.Lines);
            entity.Lines.Clear();
        }

        entity.TotalAmount = model.TotalAmount;

        foreach (var l in model.Lines)
        {
            entity.Lines.Add(new PurchaseLine
            {
                Id = l.Id,
                PurchaseId = entity.Id,
                ItemId = l.ItemId,
                Quantity = (decimal)l.Quantity,
                UnitName = l.UnitName,
                Rate = (decimal)l.Rate,
                Amount = l.Amount
            });
        }

        await _context.SaveChangesAsync();
        return model;
    }

    public async Task ConfirmAsync(Guid purchaseId)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            
            var entity = await _context.Purchases
                .Include(p => p.Lines)
                .FirstOrDefaultAsync(p => p.Id == purchaseId);
                
            if (entity == null || entity.Status != DocumentStatus.Draft)
                throw new InvalidOperationException("Purchase is not in a valid state to confirm.");
                
            entity.Number = await _numberSeriesService.GetNextNumberAsync(entity.BusinessId, DocumentType.Purchase);
            entity.Status = DocumentStatus.Confirmed;
            
            var itemIds = entity.Lines.Select(l => l.ItemId).Distinct().ToList();
            var items = await _context.Items
                .Where(i => itemIds.Contains(i.Id))
                .ToDictionaryAsync(i => i.Id);
                
            foreach (var line in entity.Lines)
            {
                if (items.TryGetValue(line.ItemId, out var item) && item.Behavior == ItemBehavior.Stock)
                {
                    decimal baseQuantity = line.Quantity;
                    if (line.UnitName != item.BaseUnit)
                    {
                        var conversion = item.Conversions.FirstOrDefault(c => c.TargetUnit == line.UnitName);
                        if (conversion != null)
                        {
                            baseQuantity = line.Quantity * (decimal)conversion.Multiplier;
                        }
                    }
                    
                    _context.InventoryTransactions.Add(new InventoryTransaction
                    {
                        BusinessId = entity.BusinessId,
                        ItemId = line.ItemId,
                        DocumentId = entity.Id,
                        Date = entity.Date,
                        Quantity = baseQuantity,
                        Value = line.Amount
                    });
                }
            }
            
            _context.PartyLedgers.Add(new PartyLedger
            {
                BusinessId = entity.BusinessId,
                PartyId = entity.PartyId,
                DocumentId = entity.Id,
                Date = entity.Date,
                Amount = entity.TotalAmount
            });
            
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        });
    }
}
