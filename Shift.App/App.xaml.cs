using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Xaml;
using Microsoft.EntityFrameworkCore;
using Shift.Core.Services;
using Shift.Core.ViewModels;
using Shift.Data;
using Shift.Data.Services;

namespace Shift.App;

public partial class App : Application
{
    public IHost Host { get; }

    private Window m_window;

    public App()
    {
        this.InitializeComponent();

        this.UnhandledException += (s, e) =>
        {
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            System.IO.File.WriteAllText(System.IO.Path.Combine(desktop, "ShiftCrashLog.txt"), e.Exception.ToString());
            e.Handled = true;
        };

        Host = Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // Register Data
                services.AddDbContext<AppDbContext>();

                // Register Services
                services.AddSingleton<ISettingsService, SettingsService>();
                services.AddSingleton<IBusinessService, BusinessService>();
                services.AddSingleton<IBusinessContext, BusinessContext>();
                services.AddSingleton<INumberSeriesService, NumberSeriesService>();
                services.AddSingleton<IPartyService, PartyService>();
                services.AddSingleton<IItemService, ItemService>();
                services.AddSingleton<IPurchaseService, Shift.Data.Services.PurchaseService>();
                services.AddSingleton<ISaleService, Shift.Data.Services.SaleService>();
                services.AddSingleton<IPaymentService, Shift.Data.Services.PaymentService>();
                services.AddSingleton<IExpenseService, Shift.Data.Services.ExpenseService>();
                services.AddSingleton<IReportService, Shift.Data.Services.ReportService>();
                services.AddSingleton<IPrintService, Shift.Printing.PrintService>();
                services.AddSingleton<IBackupService, BackupService>();

                // Register ViewModels
                services.AddTransient<SetupViewModel>();
                services.AddTransient<PurchaseEntryViewModel>();
                services.AddTransient<SalesViewModel>();
                services.AddTransient<SaleEntryViewModel>();
                services.AddTransient<PaymentEntryViewModel>();
                services.AddTransient<ExpensesViewModel>();
                services.AddTransient<ExpenseEntryViewModel>();
                services.AddTransient<ReportsViewModel>();
                services.AddSingleton<ShellViewModel>();
                services.AddTransient<SettingsViewModel>();
                services.AddTransient<PartiesViewModel>();
                services.AddTransient<PartyDetailViewModel>();
                services.AddTransient<ItemsViewModel>();
                services.AddTransient<ItemDetailViewModel>();
                services.AddTransient<PurchasesViewModel>();

                // Register Views
                services.AddTransient<MainWindow>();
            })
            .Build();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        using (var scope = Host.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            dbContext.Database.EnsureCreated();

            // Harden Database
            Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.ExecuteSqlRaw(dbContext.Database, "PRAGMA journal_mode=WAL;");
            Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.ExecuteSqlRaw(dbContext.Database, "PRAGMA synchronous=NORMAL;");
        }

        m_window = Host.Services.GetRequiredService<MainWindow>();
        m_window.Activate();
    }
}
