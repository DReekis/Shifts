using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Extensions.DependencyInjection;
using Shift.Core.Models;
using Shift.Core.Services;
using Shift.Core.ViewModels;

namespace Shift.App.Views;

public sealed partial class ItemsPage : Page
{
    public ItemsViewModel ViewModel { get; }
    private readonly IBusinessContext _businessContext;
    private readonly IItemService _itemService;

    public ItemsPage()
    {
        var services = ((App)Application.Current).Host.Services;
        ViewModel = services.GetRequiredService<ItemsViewModel>();
        _businessContext = services.GetRequiredService<IBusinessContext>();
        _itemService = services.GetRequiredService<IItemService>();
        
        this.InitializeComponent();
    }

    public static Microsoft.UI.Xaml.Visibility GetLowStockVisibility(bool isLowStock)
    {
        return isLowStock ? Microsoft.UI.Xaml.Visibility.Visible : Microsoft.UI.Xaml.Visibility.Collapsed;
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        await ViewModel.LoadAsync();
    }

    private async void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var newItem = new ItemModel { BusinessId = _businessContext.ActiveBusinessId ?? Guid.Empty, Behavior = ItemBehavior.Stock };
        var dialog = new ItemEditDialog(newItem) { XamlRoot = this.XamlRoot };
        
        var result = await dialog.ShowAsync();
        if (result == ContentDialogResult.Primary && !string.IsNullOrWhiteSpace(newItem.Name))
        {
            await _itemService.CreateItemAsync(newItem);
            await ViewModel.LoadAsync();
        }
    }

    private void ListView_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is ItemModel item)
        {
            Frame.Navigate(typeof(ItemDetailPage), item.Id);
        }
    }
}
