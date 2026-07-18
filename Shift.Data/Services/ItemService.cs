using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Shift.Core.Models;
using Shift.Core.Services;
using Shift.Data.Entities;

namespace Shift.Data.Services;

public class ItemService : IItemService
{
    private readonly AppDbContext _context;

    public ItemService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ItemModel>> GetItemsAsync(Guid businessId)
    {
        var entities = await _context.Items
            .Where(i => i.BusinessId == businessId)
            .OrderBy(i => i.Name)
            .ToListAsync();
            
        var itemIds = entities.Select(e => e.Id).ToList();
        
        var stats = await _context.InventoryTransactions
            .Where(t => t.BusinessId == businessId && itemIds.Contains(t.ItemId))
            .GroupBy(t => t.ItemId)
            .Select(g => new { 
                ItemId = g.Key, 
                Stock = g.Sum(x => x.Quantity), 
                Value = g.Sum(x => x.Value) 
            })
            .ToDictionaryAsync(x => x.ItemId);
            
        return entities.Select(e => MapToModel(e, 
            stats.TryGetValue(e.Id, out var s) ? s.Stock : 0,
            stats.TryGetValue(e.Id, out var v) ? v.Value : 0
        )).ToList();
    }

    public async Task<ItemModel?> GetItemByIdAsync(Guid id)
    {
        var entity = await _context.Items.FindAsync(id);
        if (entity == null) return null;
        
        var stats = await _context.InventoryTransactions
            .Where(t => t.ItemId == id)
            .GroupBy(t => t.ItemId)
            .Select(g => new { 
                Stock = g.Sum(x => x.Quantity), 
                Value = g.Sum(x => x.Value) 
            })
            .FirstOrDefaultAsync();
            
        return MapToModel(entity, stats?.Stock ?? 0, stats?.Value ?? 0);
    }

    public async Task<ItemModel> CreateItemAsync(ItemModel model)
    {
        var entity = new Item
        {
            BusinessId = model.BusinessId,
            Name = model.Name,
            Behavior = model.Behavior,
            BaseUnit = model.BaseUnit,
            LowStockThreshold = (decimal)model.LowStockThreshold,
            Conversions = model.Conversions.Select(c => new Data.Entities.UnitConversion
            {
                TargetUnit = c.TargetUnit,
                Multiplier = c.Multiplier
            }).ToList()
        };
        
        _context.Items.Add(entity);
        await _context.SaveChangesAsync();
        
        return MapToModel(entity);
    }

    public async Task UpdateItemAsync(ItemModel model)
    {
        var entity = await _context.Items.FindAsync(model.Id);
        if (entity != null)
        {
            entity.Name = model.Name;
            entity.Behavior = model.Behavior;
            entity.BaseUnit = model.BaseUnit;
            entity.LowStockThreshold = (decimal)model.LowStockThreshold;
            entity.Conversions = model.Conversions.Select(c => new Data.Entities.UnitConversion
            {
                TargetUnit = c.TargetUnit,
                Multiplier = c.Multiplier
            }).ToList();
            
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteItemAsync(Guid id)
    {
        var entity = await _context.Items.FindAsync(id);
        if (entity != null)
        {
            _context.Items.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    private static ItemModel MapToModel(Item i, decimal stockOnHand = 0, decimal currentValuation = 0)
    {
        var model = new ItemModel
        {
            Id = i.Id,
            BusinessId = i.BusinessId,
            Name = i.Name,
            Behavior = i.Behavior,
            BaseUnit = i.BaseUnit,
            LowStockThreshold = (double)i.LowStockThreshold,
            StockOnHand = stockOnHand,
            CurrentValuation = currentValuation
        };
        
        foreach (var c in i.Conversions)
        {
            model.Conversions.Add(new UnitConversionModel 
            {
                TargetUnit = c.TargetUnit,
                Multiplier = c.Multiplier
            });
        }
        
        return model;
    }
}
