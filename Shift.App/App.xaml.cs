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
                services.AddSingleton<IPurchaseService, PurchaseService>();
                services.AddSingleton<IBackupService, BackupService>();

                // Register ViewModels
                services.AddTransient<SetupViewModel>();
                services.AddSingleton<ShellViewModel>();
                services.AddTransient<SettingsViewModel>();
                services.AddTransient<PartiesViewModel>();
                services.AddTransient<PartyDetailViewModel>();
                services.AddTransient<ItemsViewModel>();
                services.AddTransient<ItemDetailViewModel>();
                services.AddTransient<PurchasesViewModel>();
                services.AddTransient<PurchaseEntryViewModel>();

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
            dbContext.Database.Migrate();

            // Harden Database
            Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.ExecuteSqlRaw(dbContext.Database, "PRAGMA journal_mode=WAL;");
            Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.ExecuteSqlRaw(dbContext.Database, "PRAGMA synchronous=NORMAL;");
        }

        m_window = Host.Services.GetRequiredService<MainWindow>();
        m_window.Activate();
    }
}
