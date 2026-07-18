using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Shift.Core.Models;
using Shift.Core.Services;
using Shift.Data.Entities;

namespace Shift.Data.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _context;

    public ReportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<RegisterReportLineModel>> GetPurchaseRegisterAsync(Guid businessId, DateTimeOffset startDate, DateTimeOffset endDate)
    {
        var purchases = await _context.Purchases
            .Include(p => p.Lines)
            .Include(p => p.Party)
            .Where(p => p.BusinessId == businessId && p.Status == DocumentStatus.Confirmed && p.Date >= startDate && p.Date <= endDate)
            .OrderBy(p => p.Date)
            .ToListAsync();

        var itemIds = purchases.SelectMany(p => p.Lines.Select(l => l.ItemId)).Distinct().ToList();
        var items = await _context.Items.Where(i => itemIds.Contains(i.Id)).ToDictionaryAsync(i => i.Id);

        var result = new List<RegisterReportLineModel>();
        foreach (var p in purchases)
        {
            foreach (var l in p.Lines)
            {
                var item = items.TryGetValue(l.ItemId, out var i) ? i : null;
                result.Add(new RegisterReportLineModel
                {
                    Date = p.Date,
                    InvoiceNumber = p.Number ?? string.Empty,
                    PartyName = p.Party?.Name ?? string.Empty,
                    Gstin = p.Party?.Gstin ?? string.Empty,
                    ItemName = item?.Name ?? string.Empty,
                    HSN = item?.HSN ?? string.Empty,
                    Quantity = l.Quantity,
                    Unit = l.UnitName,
                    Rate = l.Rate,
                    TaxableAmount = l.Amount,
                    CgstAmount = l.CgstAmount,
                    SgstAmount = l.SgstAmount,
                    IgstAmount = l.IgstAmount,
                    TotalAmount = l.Amount + l.CgstAmount + l.SgstAmount + l.IgstAmount
                });
            }
        }

        return result;
    }

    public async Task<List<RegisterReportLineModel>> GetSalesRegisterAsync(Guid businessId, DateTimeOffset startDate, DateTimeOffset endDate)
    {
        var sales = await _context.Sales
            .Include(s => s.Lines)
            .Include(s => s.Party)
            .Where(s => s.BusinessId == businessId && s.Status == DocumentStatus.Confirmed && s.Date >= startDate && s.Date <= endDate)
            .OrderBy(s => s.Date)
            .ToListAsync();

        var itemIds = sales.SelectMany(s => s.Lines.Select(l => l.ItemId)).Distinct().ToList();
        var items = await _context.Items.Where(i => itemIds.Contains(i.Id)).ToDictionaryAsync(i => i.Id);

        var result = new List<RegisterReportLineModel>();
        foreach (var s in sales)
        {
            foreach (var l in s.Lines)
            {
                var item = items.TryGetValue(l.ItemId, out var i) ? i : null;
                result.Add(new RegisterReportLineModel
                {
                    Date = s.Date,
                    InvoiceNumber = s.Number ?? string.Empty,
                    PartyName = s.Party?.Name ?? string.Empty,
                    Gstin = s.Party?.Gstin ?? string.Empty,
                    ItemName = item?.Name ?? string.Empty,
                    HSN = item?.HSN ?? string.Empty,
                    Quantity = l.Quantity,
                    Unit = l.UnitName,
                    Rate = l.Rate,
                    TaxableAmount = l.Amount,
                    CgstAmount = l.CgstAmount,
                    SgstAmount = l.SgstAmount,
                    IgstAmount = l.IgstAmount,
                    TotalAmount = l.Amount + l.CgstAmount + l.SgstAmount + l.IgstAmount
                });
            }
        }

        return result;
    }

    public async Task<List<OutstandingReportLineModel>> GetOutstandingByPartyAsync(Guid businessId, DateTimeOffset endDate)
    {
        var parties = await _context.Parties
            .Where(p => p.BusinessId == businessId)
            .ToDictionaryAsync(p => p.Id);

        var ledgers = await _context.PartyLedgers
            .Where(l => l.BusinessId == businessId && l.Date <= endDate)
            .GroupBy(l => l.PartyId)
            .Select(g => new { PartyId = g.Key, Balance = g.Sum(x => x.Amount) })
            .ToListAsync();

        var result = new List<OutstandingReportLineModel>();
        foreach (var l in ledgers)
        {
            if (l.Balance == 0) continue;
            
            var party = parties.TryGetValue(l.PartyId, out var p) ? p : null;
            if (party == null) continue;

            result.Add(new OutstandingReportLineModel
            {
                PartyName = party.Name,
                Gstin = party.Gstin,
                MoneyToReceive = l.Balance > 0 ? l.Balance : 0,
                MoneyToPay = l.Balance < 0 ? Math.Abs(l.Balance) : 0
            });
        }

        return result.OrderBy(r => r.PartyName).ToList();
    }

    public async Task<List<StockSummaryLineModel>> GetStockSummaryAsync(Guid businessId, DateTimeOffset startDate, DateTimeOffset endDate)
    {
        var stockItems = await _context.Items
            .Where(i => i.BusinessId == businessId && i.Behavior == ItemBehavior.Stock)
            .ToListAsync();

        var itemIds = stockItems.Select(i => i.Id).ToList();

        var transactions = await _context.InventoryTransactions
            .Where(t => t.BusinessId == businessId && t.Date <= endDate && itemIds.Contains(t.ItemId))
            .ToListAsync();

        var result = new List<StockSummaryLineModel>();
        foreach (var item in stockItems)
        {
            var itemTrans = transactions.Where(t => t.ItemId == item.Id).ToList();
            
            var opening = itemTrans.Where(t => t.Date < startDate).ToList();
            var period = itemTrans.Where(t => t.Date >= startDate).ToList();
            var inwards = period.Where(t => t.Quantity > 0).ToList();
            var outwards = period.Where(t => t.Quantity < 0).ToList();
            
            decimal opQty = opening.Sum(t => t.Quantity);
            decimal opVal = opening.Sum(t => t.Value);
            
            decimal inQty = inwards.Sum(t => t.Quantity);
            decimal inVal = inwards.Sum(t => t.Value);
            
            decimal outQty = Math.Abs(outwards.Sum(t => t.Quantity));
            decimal outVal = Math.Abs(outwards.Sum(t => t.Value));
            
            decimal clQty = opQty + inQty - outQty;
            decimal clVal = opVal + inVal - outVal;

            if (opQty == 0 && inQty == 0 && outQty == 0 && clQty == 0)
                continue;

            result.Add(new StockSummaryLineModel
            {
                ItemName = item.Name,
                BaseUnit = item.BaseUnit,
                OpeningQuantity = opQty,
                OpeningValue = opVal,
                InwardQuantity = inQty,
                InwardValue = inVal,
                OutwardQuantity = outQty,
                OutwardValue = outVal,
                ClosingQuantity = clQty,
                ClosingValue = clVal
            });
        }

        return result.OrderBy(r => r.ItemName).ToList();
    }
}
