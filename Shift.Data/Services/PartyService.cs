using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Shift.Core.Models;
using Shift.Core.Services;
using Shift.Data.Entities;

namespace Shift.Data.Services;

public class PartyService : IPartyService
{
    private readonly AppDbContext _context;

    public PartyService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PartyModel>> GetPartiesAsync(Guid businessId)
    {
        var entities = await _context.Parties
            .Where(p => p.BusinessId == businessId)
            .OrderBy(p => p.Name)
            .ToListAsync();
            
        return entities.Select(MapToModel).ToList();
    }

    public async Task<PartyModel?> GetPartyByIdAsync(Guid id)
    {
        var entity = await _context.Parties.FindAsync(id);
        return entity == null ? null : MapToModel(entity);
    }

    public async Task<PartyModel> CreatePartyAsync(PartyModel model)
    {
        var entity = new Party
        {
            BusinessId = model.BusinessId,
            Name = model.Name,
            Phone = model.Phone,
            Address = model.Address,
            Roles = model.Roles
        };
        
        _context.Parties.Add(entity);
        await _context.SaveChangesAsync();
        
        return MapToModel(entity);
    }

    public async Task UpdatePartyAsync(PartyModel model)
    {
        var entity = await _context.Parties.FindAsync(model.Id);
        if (entity != null)
        {
            entity.Name = model.Name;
            entity.Phone = model.Phone;
            entity.Address = model.Address;
            entity.Roles = model.Roles;
            
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeletePartyAsync(Guid id)
    {
        var entity = await _context.Parties.FindAsync(id);
        if (entity != null)
        {
            _context.Parties.Remove(entity); // Handled by interceptor for soft delete
            await _context.SaveChangesAsync();
        }
    }

    private static PartyModel MapToModel(Party p)
    {
        return new PartyModel
        {
            Id = p.Id,
            BusinessId = p.BusinessId,
            Name = p.Name,
            Phone = p.Phone,
            Address = p.Address,
            Roles = p.Roles
        };
    }
}
