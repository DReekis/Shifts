using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shift.Data;
using Shift.Data.Entities;
using Shift.Data.Services;
using Xunit;

namespace Shift.Tests.DataTests;

public class BackupTests : IDisposable
{
    private readonly string _tempFolder;
    private readonly string _dbPath;
    private readonly string _zipPath;

    public BackupTests()
    {
        _tempFolder = Path.Combine(Path.GetTempPath(), $"ShiftBackupTest_{Guid.NewGuid()}");
        Directory.CreateDirectory(_tempFolder);
        _dbPath = Path.Combine(_tempFolder, "shift.db");
        _zipPath = Path.Combine(_tempFolder, "backup.zip");
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(_tempFolder))
        {
            try { Directory.Delete(_tempFolder, true); } catch { }
        }
    }

    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={_dbPath}")
            .Options;
            
        var context = new AppDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    [Fact]
    public async Task BackupAndRestore_RoundTrip_PreservesData()
    {
        var businessId = Guid.NewGuid();
        
        // 1. Create DB and insert data
        using (var context = CreateContext())
        {
            var business = new Business { Id = businessId, Name = "Test Business" };
            context.Businesses.Add(business);
            
            var party = new Party { Id = Guid.NewGuid(), BusinessId = businessId, Name = "Test Party", RolesJson = "[]" };
            context.Parties.Add(party);
            
            await context.SaveChangesAsync();
        }

        // 2. Perform Backup
        using (var context = CreateContext())
        {
            var backupService = new BackupService(context);
            await backupService.BackupAsync(_zipPath);
        }

        Assert.True(File.Exists(_zipPath));

        // 3. Corrupt/Delete the database
        SqliteConnection.ClearAllPools();
        File.Delete(_dbPath);
        Assert.False(File.Exists(_dbPath));

        // 4. Perform Restore
        using (var context = CreateContext())
        {
            var backupService = new BackupService(context);
            await backupService.RestoreAsync(_zipPath);
        }

        // 5. Verify Data is back
        using (var context = CreateContext())
        {
            var business = await context.Businesses.FirstOrDefaultAsync(b => b.Id == businessId);
            Assert.NotNull(business);
            Assert.Equal("Test Business", business.Name);
            
            var party = await context.Parties.FirstOrDefaultAsync(p => p.BusinessId == businessId);
            Assert.NotNull(party);
            Assert.Equal("Test Party", party.Name);
        }
    }
}
