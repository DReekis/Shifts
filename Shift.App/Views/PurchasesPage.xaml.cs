using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Extensions.DependencyInjection;
using Shift.Core.Models;
using Shift.Core.ViewModels;

namespace Shift.App.Views;

public sealed partial class PurchasesPage : Page
{
    public PurchasesViewModel ViewModel { get; }

    public PurchasesPage()
    {
        var services = ((App)Application.Current).Host.Services;
        ViewModel = services.GetRequiredService<PurchasesViewModel>();
        this.InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        await ViewModel.LoadAsync();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(PurchaseEntryPage));
    }

    private void ListView_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is PurchaseModel purchase)
        {
            Frame.Navigate(typeof(PurchaseEntryPage), purchase.Id);
        }
    }
}
