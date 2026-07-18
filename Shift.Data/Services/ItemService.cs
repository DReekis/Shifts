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
            
        return entities.Select(MapToModel).ToList();
    }

    public async Task<ItemModel?> GetItemByIdAsync(Guid id)
    {
        var entity = await _context.Items.FindAsync(id);
        return entity == null ? null : MapToModel(entity);
    }

    public async Task<ItemModel> CreateItemAsync(ItemModel model)
    {
        var entity = new Item
        {
            BusinessId = model.BusinessId,
            Name = model.Name,
            Behavior = model.Behavior,
            BaseUnit = model.BaseUnit,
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

    private static ItemModel MapToModel(Item i)
    {
        var model = new ItemModel
        {
            Id = i.Id,
            BusinessId = i.BusinessId,
            Name = i.Name,
            Behavior = i.Behavior,
            BaseUnit = i.BaseUnit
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
