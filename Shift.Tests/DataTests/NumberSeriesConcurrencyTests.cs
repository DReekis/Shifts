using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shift.Core.Models;
using Shift.Data;
using Shift.Data.Services;
using Xunit;

namespace Shift.Tests.DataTests;

public class NumberSeriesConcurrencyTests : IDisposable
{
    private readonly SqliteConnection _masterConnection;
    private readonly DbContextOptions<AppDbContext> _options;

    public NumberSeriesConcurrencyTests()
    {
        _masterConnection = new SqliteConnection("DataSource=file:concurrencytest?mode=memory&cache=shared");
        _masterConnection.Open();

        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("DataSource=file:concurrencytest?mode=memory&cache=shared")
            .Options;

        using var context = new AppDbContext(_options);
        context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _masterConnection.Close();
        _masterConnection.Dispose();
    }

    private AppDbContext CreateContext()
    {
        return new AppDbContext(_options);
    }

    [Fact]
    public async Task GetNextNumberAsync_ConcurrentCalls_NeverReturnsDuplicates()
    {
        var businessId = Guid.NewGuid();
        var documentType = DocumentType.Purchase;
        
        int taskCount = 50;
        var generatedNumbers = new ConcurrentBag<string>();
        var tasks = new Task[taskCount];
        
        for (int i = 0; i < taskCount; i++)
        {
            tasks[i] = Task.Run(async () => 
            {
                using var context = CreateContext();
                var service = new NumberSeriesService(context);
                
                int retries = 5;
                while (retries > 0)
                {
                    try
                    {
                        var number = await service.GetNextNumberAsync(businessId, documentType);
                        generatedNumbers.Add(number);
                        break;
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        // Standard EF Core concurrency hit
                        retries--;
                        if (retries == 0) throw;
                        await Task.Delay(5);
                    }
                    catch (SqliteException ex) when (ex.SqliteErrorCode == 5 || ex.SqliteErrorCode == 6) // SQLITE_BUSY or SQLITE_LOCKED
                    {
                        retries--;
                        if (retries == 0) throw;
                        await Task.Delay(10);
                    }
                }
            });
        }
        
        await Task.WhenAll(tasks);
        
        Assert.Equal(taskCount, generatedNumbers.Count);
        
        var distinctNumbers = generatedNumbers.Distinct().ToList();
        Assert.Equal(taskCount, distinctNumbers.Count);
    }
}
