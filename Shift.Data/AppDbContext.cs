using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Shift.Data.Entities;
using Shift.Data.Infrastructure;

namespace Shift.Data;

public class AppDbContext : DbContext
{
    public DbSet<Business> Businesses => Set<Business>();
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();
    public DbSet<NumberSeries> NumberSeries => Set<NumberSeries>();
    public DbSet<Party> Parties => Set<Party>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseLine> PurchaseLines => Set<PurchaseLine>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleLine> SaleLines => Set<SaleLine>();
    public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();
    public DbSet<PartyLedger> PartyLedgers => Set<PartyLedger>();
    public DbSet<MoneyAccount> MoneyAccounts => Set<MoneyAccount>();
    public DbSet<MoneyLedger> MoneyLedgers => Set<MoneyLedger>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PaymentAllocation> PaymentAllocations => Set<PaymentAllocation>();
    public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();
    public DbSet<Expense> Expenses => Set<Expense>();

    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var shiftDir = Path.Combine(appDataPath, "Shift");
            
            if (!Directory.Exists(shiftDir))
            {
                Directory.CreateDirectory(shiftDir);
            }

            var dbPath = Path.Combine(shiftDir, "shift.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        optionsBuilder.AddInterceptors(new AuditInterceptor());
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<NumberSeries>()
            .HasIndex(e => new { e.BusinessId, e.DocumentType })
            .IsUnique();

        modelBuilder.Entity<Item>()
            .OwnsMany(i => i.Conversions, builder =>
            {
                builder.ToJson();
            });

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(AppDbContext).GetMethod(nameof(SetGlobalQueryFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                    ?.MakeGenericMethod(entityType.ClrType);
                method?.Invoke(null, new object[] { modelBuilder });
            }
        }
    }

    private static void SetGlobalQueryFilter<T>(ModelBuilder builder) where T : BaseEntity
    {
        builder.Entity<T>().HasQueryFilter(e => !e.IsDeleted);
    }
}
