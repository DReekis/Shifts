using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Shift.Core.Models;
using Shift.Core.Services;
using Shift.Data.Entities;

namespace Shift.Data.Services;

public class NumberSeriesService : INumberSeriesService
{
    private readonly AppDbContext _context;

    public NumberSeriesService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<NumberSeriesModel>> GetAllSeriesAsync(Guid businessId)
    {
        var existing = await _context.NumberSeries
            .Where(ns => ns.BusinessId == businessId)
            .ToListAsync();
            
        var allTypes = Enum.GetValues<DocumentType>();
        
        bool missingFound = false;
        foreach (var docType in allTypes)
        {
            if (!existing.Any(e => e.DocumentType == docType))
            {
                var newSeries = new NumberSeries
                {
                    BusinessId = businessId,
                    DocumentType = docType,
                    Prefix = docType.ToString().Substring(0, 3).ToUpperInvariant() + "-",
                    CurrentNumber = 0
                };
                _context.NumberSeries.Add(newSeries);
                existing.Add(newSeries);
                missingFound = true;
            }
        }
        
        if (missingFound)
        {
            await _context.SaveChangesAsync();
        }

        return existing.Select(e => new NumberSeriesModel
        {
            Id = e.Id,
            BusinessId = e.BusinessId,
            DocumentType = e.DocumentType,
            Prefix = e.Prefix,
            Suffix = e.Suffix,
            CurrentNumber = e.CurrentNumber,
            FinancialYearId = e.FinancialYearId
        }).ToList();
    }

    public async Task UpdateSeriesAsync(NumberSeriesModel model)
    {
        var entity = await _context.NumberSeries.FindAsync(model.Id);
        if (entity != null)
        {
            entity.Prefix = model.Prefix;
            entity.Suffix = model.Suffix;
            entity.CurrentNumber = model.CurrentNumber;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<string> GetNextNumberAsync(Guid businessId, DocumentType documentType)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

        try
        {
            var series = await _context.NumberSeries
                .FirstOrDefaultAsync(ns => ns.BusinessId == businessId && ns.DocumentType == documentType);

            if (series == null)
            {
                series = new NumberSeries
                {
                    BusinessId = businessId,
                    DocumentType = documentType,
                    Prefix = documentType.ToString().Substring(0, 3).ToUpperInvariant() + "-",
                    CurrentNumber = 0
                };
                _context.NumberSeries.Add(series);
            }

            series.CurrentNumber++;
            var nextNum = series.CurrentNumber;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            var prefix = series.Prefix ?? string.Empty;
            var suffix = series.Suffix ?? string.Empty;
            return $"{prefix}{nextNum:D4}{suffix}";
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
