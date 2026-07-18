using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.Extensions.DependencyInjection;
using Shift.Core.Services;
using Shift.Core.ViewModels;

namespace Shift.App.Views;

public sealed partial class ItemDetailPage : Page
{
    public ItemDetailViewModel ViewModel { get; }
    private readonly IItemService _itemService;

    public Visibility ItemVisibility => ViewModel.Item != null ? Visibility.Visible : Visibility.Collapsed;

    public ItemDetailPage()
    {
        var services = ((App)Application.Current).Host.Services;
        ViewModel = services.GetRequiredService<ItemDetailViewModel>();
        _itemService = services.GetRequiredService<IItemService>();
        
        ViewModel.PropertyChanged += (s, e) => 
        {
            if (e.PropertyName == nameof(ViewModel.Item))
            {
                Bindings.Update();
            }
        };

        this.InitializeComponent();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is Guid itemId)
        {
            await ViewModel.LoadAsync(itemId);
        }
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        if (Frame.CanGoBack)
        {
            Frame.GoBack();
        }
    }

    private async void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (ViewModel.Item == null) return;
        
        var dialog = new ItemEditDialog(ViewModel.Item) { XamlRoot = this.XamlRoot };
        var result = await dialog.ShowAsync();
        
        if (result == ContentDialogResult.Primary)
        {
            await _itemService.UpdateItemAsync(ViewModel.Item);
            await ViewModel.LoadAsync(ViewModel.Item.Id);
        }
    }

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (ViewModel.Item == null) return;

        var dialog = new ContentDialog
        {
            Title = "Delete Item?",
            Content = $"Are you sure you want to delete {ViewModel.Item.Name}?",
            PrimaryButtonText = "Delete",
            CloseButtonText = "Cancel",
            XamlRoot = this.XamlRoot
        };

        var result = await dialog.ShowAsync();
        if (result == ContentDialogResult.Primary)
        {
            await ViewModel.DeleteCommand.ExecuteAsync(null);
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }
    }
}
