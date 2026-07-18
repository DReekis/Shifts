using System;
using Microsoft.UI.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Shift.Core.Services;
using Shift.Core.ViewModels;
using Shift.App.Views;

namespace Shift.App;

public sealed partial class MainWindow : Window
{
    public ShellViewModel ViewModel { get; }

    public MainWindow()
    {
        ViewModel = ((App)Application.Current).Host.Services.GetRequiredService<ShellViewModel>();
        this.InitializeComponent();
        
        this.Activated += MainWindow_Activated;
    }

    private async void MainWindow_Activated(object sender, WindowActivatedEventArgs args)
    {
        this.Activated -= MainWindow_Activated;
        
        var businessService = ((App)Application.Current).Host.Services.GetRequiredService<IBusinessService>();
        var businessContext = ((App)Application.Current).Host.Services.GetRequiredService<IBusinessContext>();
        
        await businessContext.InitializeAsync();
        
        if (await businessService.HasAnyBusinessAsync())
        {
            await ViewModel.InitializeAsync();
            ContentFrame.Navigate(typeof(DashboardPage));
        }
        else
        {
            var setupViewModel = ((App)Application.Current).Host.Services.GetRequiredService<SetupViewModel>();
            setupViewModel.SetupCompleted += async (s, e) =>
            {
                await ViewModel.InitializeAsync();
                ContentFrame.Navigate(typeof(DashboardPage));
            };
            ContentFrame.Navigate(typeof(SetupPage));
        }
    }

    private void NavView_SelectionChanged(Microsoft.UI.Xaml.Controls.NavigationView sender, Microsoft.UI.Xaml.Controls.NavigationViewSelectionChangedEventArgs args)
    {
        if (args.IsSettingsSelected)
        {
            ContentFrame.Navigate(typeof(SettingsPage));
        }
        else if (args.SelectedItemContainer != null)
        {
            var tag = args.SelectedItemContainer.Tag?.ToString();
            if (tag == "Home")
            {
                ContentFrame.Navigate(typeof(DashboardPage));
            }
            else if (tag == "Parties")
            {
                ContentFrame.Navigate(typeof(PartiesPage));
            }
            else if (tag == "Items")
            {
                ContentFrame.Navigate(typeof(ItemsPage));
            }
            else if (tag == "Purchase")
            {
                ContentFrame.Navigate(typeof(PurchasesPage));
            }
            else if (tag == "Sales")
            {
                ContentFrame.Navigate(typeof(SalesPage));
            }
            else if (tag == "Payment")
            {
                ContentFrame.Navigate(typeof(PaymentEntryPage));
            }
            else if (tag == "Expenses")
            {
                ContentFrame.Navigate(typeof(ExpensesPage));
            }
            else if (tag == "Reports")
            {
                ContentFrame.Navigate(typeof(ReportsPage));
            }
        }
    }
}
