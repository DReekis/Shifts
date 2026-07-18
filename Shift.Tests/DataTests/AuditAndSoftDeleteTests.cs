using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Shift.Data;
using Shift.Data.Entities;
using Xunit;

namespace Shift.Tests.DataTests;

public class AuditAndSoftDeleteTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;
        
        var context = new AppDbContext(options);
        context.Database.OpenConnection();
        context.Database.EnsureCreated();
        return context;
    }

    [Fact]
    public async Task SoftDelete_HidesRowFromNormalQueries()
    {
        using var context = CreateContext();

        var business = new Business
        {
            Name = "Test Business",
            FinancialYearStartDate = new DateTime(2025, 4, 1)
        };
        
        context.Businesses.Add(business);
        await context.SaveChangesAsync();

        var dbBusiness = await context.Businesses.FirstAsync();
        context.Businesses.Remove(dbBusiness);
        await context.SaveChangesAsync();

        var businessesCount = await context.Businesses.CountAsync();
        Assert.Equal(0, businessesCount);

        // Verify it exists if we ignore the filter
        var unfilteredCount = await context.Businesses.IgnoreQueryFilters().CountAsync();
        Assert.Equal(1, unfilteredCount);
        
        var softDeletedRow = await context.Businesses.IgnoreQueryFilters().FirstAsync();
        Assert.True(softDeletedRow.IsDeleted);
    }

    [Fact]
    public async Task Update_WritesAuditEntryWithChangedFields()
    {
        using var context = CreateContext();

        var business = new Business
        {
            Name = "Old Name",
            FinancialYearStartDate = new DateTime(2025, 4, 1)
        };
        
        context.Businesses.Add(business);
        await context.SaveChangesAsync();

        business.Name = "New Name";
        await context.SaveChangesAsync();

        var auditEntries = await context.AuditEntries.ToListAsync();
        
        // We expect one audit entry for the update
        var updateEntry = auditEntries.FirstOrDefault(e => e.Action == "Update" && e.EntityName == nameof(Business));
        Assert.NotNull(updateEntry);
        
        Assert.Contains("Old Name", updateEntry.ChangedFields);
        Assert.Contains("New Name", updateEntry.ChangedFields);
        
        // Verify RowVersion was bumped
        var dbBusiness = await context.Businesses.FirstAsync();
        Assert.Equal(2, dbBusiness.RowVersion);
    }
}
