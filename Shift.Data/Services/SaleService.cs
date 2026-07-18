using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Shift.Core.Models;
using Shift.Core.Services;
using Shift.Data.Entities;

namespace Shift.Data.Services;

public class SaleService : ISaleService
{
    private readonly AppDbContext _context;
    private readonly INumberSeriesService _numberSeriesService;

    public SaleService(AppDbContext context, INumberSeriesService numberSeriesService)
    {
        _context = context;
        _numberSeriesService = numberSeriesService;
    }

    public async Task<List<SaleModel>> GetSalesAsync(Guid businessId)
    {
        var entities = await _context.Sales
            .Where(p => p.BusinessId == businessId)
            .OrderByDescending(p => p.Date)
            .ToListAsync();
            
        return entities.Select(e => new SaleModel
        {
            Id = e.Id,
            BusinessId = e.BusinessId,
            PartyId = e.PartyId,
            Date = e.Date,
            Number = e.Number,
            Status = e.Status
        }).ToList();
    }

    public async Task<SaleModel?> GetSaleByIdAsync(Guid id)
    {
        var entity = await _context.Sales
            .Include(p => p.Lines)
            .FirstOrDefaultAsync(p => p.Id == id);
            
        if (entity == null) return null;
        
        var model = new SaleModel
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

    public async Task<SaleModel> SaveDraftAsync(SaleModel model)
    {
        Sale? entity = await _context.Sales
            .Include(p => p.Lines)
            .FirstOrDefaultAsync(p => p.Id == model.Id);

        if (entity == null)
        {
            entity = new Sale
            {
                Id = model.Id,
                BusinessId = model.BusinessId,
                PartyId = model.PartyId,
                Date = model.Date,
                Status = DocumentStatus.Draft,
                Number = null
            };
            _context.Sales.Add(entity);
        }
        else
        {
            if (entity.Status != DocumentStatus.Draft)
                throw new InvalidOperationException("Cannot edit a confirmed sale.");
                
            entity.PartyId = model.PartyId;
            entity.Date = model.Date;
            _context.SaleLines.RemoveRange(entity.Lines);
            entity.Lines.Clear();
        }

        entity.TotalAmount = model.TotalAmount;

        foreach (var l in model.Lines)
        {
            entity.Lines.Add(new SaleLine
            {
                Id = l.Id,
                SaleId = entity.Id,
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

    public async Task ConfirmAsync(Guid saleId)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            
            var entity = await _context.Sales
                .Include(p => p.Lines)
                .FirstOrDefaultAsync(p => p.Id == saleId);
                
            if (entity == null || entity.Status != DocumentStatus.Draft)
                throw new InvalidOperationException("Sale is not in a valid state to confirm.");
                
            entity.Number = await _numberSeriesService.GetNextNumberAsync(entity.BusinessId, DocumentType.Sale);
            entity.Status = DocumentStatus.Confirmed;
            
            var itemIds = entity.Lines.Select(l => l.ItemId).Distinct().ToList();
            var items = await _context.Items
                .Where(i => itemIds.Contains(i.Id))
                .ToDictionaryAsync(i => i.Id);
                
            var pastTransactions = await _context.InventoryTransactions
                .Where(t => t.BusinessId == entity.BusinessId && itemIds.Contains(t.ItemId))
                .ToListAsync();
                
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
                    
                    var itemHistory = pastTransactions.Where(t => t.ItemId == line.ItemId).ToList();
                    decimal currentStock = itemHistory.Sum(t => t.Quantity);
                    decimal currentValuation = itemHistory.Sum(t => t.Value);
                    
                    decimal avgCost = 0;
                    if (currentStock > 0)
                    {
                        avgCost = currentValuation / currentStock;
                    }
                    
                    decimal transactionValue = baseQuantity * avgCost;
                    
                    _context.InventoryTransactions.Add(new InventoryTransaction
                    {
                        BusinessId = entity.BusinessId,
                        ItemId = line.ItemId,
                        DocumentId = entity.Id,
                        Date = entity.Date,
                        Quantity = -baseQuantity, // Negative for Sale (decrease stock)
                        Value = -transactionValue // Draw down the valuation
                    });
                    
                    // Add to memory list so subsequent lines in the same document use the updated pool
                    pastTransactions.Add(new InventoryTransaction
                    {
                        ItemId = line.ItemId,
                        Quantity = -baseQuantity,
                        Value = -transactionValue
                    });
                }
            }
            
            _context.PartyLedgers.Add(new PartyLedger
            {
                BusinessId = entity.BusinessId,
                PartyId = entity.PartyId,
                DocumentId = entity.Id,
                Date = entity.Date,
                Amount = -entity.TotalAmount // Negative for Debit (Money to Collect from Party)
            });
            
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        });
    }

    public async Task<List<string>> CheckOversoldItemsAsync(SaleModel model)
    {
        var warnings = new List<string>();
        var itemIds = model.Lines.Where(l => l.ItemId != Guid.Empty).Select(l => l.ItemId).Distinct().ToList();
        
        if (!itemIds.Any()) return warnings;
        
        var items = await _context.Items.Where(i => itemIds.Contains(i.Id)).ToDictionaryAsync(i => i.Id);
        
        // Get current stock
        var currentStocks = await _context.InventoryTransactions
            .Where(t => t.BusinessId == model.BusinessId && itemIds.Contains(t.ItemId))
            .GroupBy(t => t.ItemId)
            .Select(g => new { ItemId = g.Key, TotalQuantity = g.Sum(x => x.Quantity) })
            .ToDictionaryAsync(x => x.ItemId, x => x.TotalQuantity);

        foreach (var lineGroup in model.Lines.Where(l => l.ItemId != Guid.Empty).GroupBy(l => l.ItemId))
        {
            var itemId = lineGroup.Key;
            if (items.TryGetValue(itemId, out var item) && item.Behavior == ItemBehavior.Stock)
            {
                decimal totalLineQty = 0;
                foreach (var line in lineGroup)
                {
                    decimal baseQty = (decimal)line.Quantity;
                    if (line.UnitName != item.BaseUnit)
                    {
                        var conversion = item.Conversions.FirstOrDefault(c => c.TargetUnit == line.UnitName);
                        if (conversion != null)
                        {
                            baseQty *= (decimal)conversion.Multiplier;
                        }
                    }
                    totalLineQty += baseQty;
                }
                
                decimal currentStock = currentStocks.TryGetValue(itemId, out var stock) ? stock : 0;
                if (currentStock - totalLineQty < 0)
                {
                    warnings.Add($"{item.Name} (Current Stock: {currentStock} {item.BaseUnit}, Attempting to sell: {totalLineQty} {item.BaseUnit})");
                }
            }
        }
        
        return warnings;
    }
}
