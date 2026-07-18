using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.Extensions.DependencyInjection;
using Shift.Core.Models;
using Shift.Core.ViewModels;

namespace Shift.App.Views;

public sealed partial class PurchaseEntryPage : Page
{
    public PurchaseEntryViewModel ViewModel { get; }
    
    public bool IsDraft => ViewModel.Purchase.Status == DocumentStatus.Draft;
    public bool IsConfirmed => ViewModel.Purchase.Status == DocumentStatus.Confirmed;

    public PurchaseEntryPage()
    {
        var services = ((App)Application.Current).Host.Services;
        ViewModel = services.GetRequiredService<PurchaseEntryViewModel>();
        
        ViewModel.PropertyChanged += (s, e) => 
        {
            if (e.PropertyName == nameof(ViewModel.Purchase))
            {
                Bindings.Update();
            }
        };

        this.InitializeComponent();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        Guid? existingId = e.Parameter as Guid?;
        await ViewModel.InitializeAsync(existingId);
        Bindings.Update();
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        if (Frame.CanGoBack)
        {
            Frame.GoBack();
        }
    }

    private async void PrintButton_Click(object sender, RoutedEventArgs e)
    {
        var services = ((App)Application.Current).Host.Services;
        var printService = services.GetRequiredService<Shift.Core.Services.IPrintService>();
        var businessContext = services.GetRequiredService<Shift.Core.Services.IBusinessContext>();
        
        if (ViewModel.Purchase.Status == DocumentStatus.Confirmed && 
            ViewModel.SelectedParty != null && 
            businessContext.ActiveBusiness != null)
        {
            var pdfBytes = printService.GenerateReceiptPdf(ViewModel.Purchase, businessContext.ActiveBusiness, ViewModel.SelectedParty);
            
            // We use standard PInvoke to get the Main Window Handle
            var window = ((App)Application.Current).GetType().GetProperty("MainWindow")?.GetValue(Application.Current);
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
            
            var dialog = new PrintPreviewDialog(pdfBytes, hwnd) { XamlRoot = this.XamlRoot };
            await dialog.ShowAsync();
        }
    }
}
