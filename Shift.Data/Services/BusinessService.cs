using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Shift.Core.Models;
using Shift.Core.Services;
using Shift.Data.Entities;

namespace Shift.Data.Services;

public class BusinessService : IBusinessService
{
    private readonly AppDbContext _context;

    public BusinessService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> HasAnyBusinessAsync()
    {
        return await _context.Businesses.AnyAsync();
    }

    public async Task<List<BusinessModel>> GetBusinessesAsync()
    {
        return await _context.Businesses
            .Select(b => new BusinessModel
            {
                Id = b.Id,
                Name = b.Name,
                GSTIN = b.GSTIN,
                Address = b.Address,
                FinancialYearStartDate = b.FinancialYearStartDate
            })
            .ToListAsync();
    }

    public async Task<BusinessModel> CreateBusinessAsync(string name, string? gstin, string? address, DateTime financialYearStartDate)
    {
        var business = new Business
        {
            Name = name,
            GSTIN = gstin,
            Address = address,
            FinancialYearStartDate = financialYearStartDate
        };

        _context.Businesses.Add(business);
        await _context.SaveChangesAsync();

        return new BusinessModel
        {
            Id = business.Id,
            Name = business.Name,
            GSTIN = business.GSTIN,
            Address = business.Address,
            FinancialYearStartDate = business.FinancialYearStartDate
        };
    }
}
