using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.Extensions.DependencyInjection;
using Shift.Core.Services;
using Shift.Core.ViewModels;

namespace Shift.App.Views;

public sealed partial class PartyDetailPage : Page
{
    public PartyDetailViewModel ViewModel { get; }
    private readonly IPartyService _partyService;

    public Visibility PartyVisibility => ViewModel.Party != null ? Visibility.Visible : Visibility.Collapsed;

    public PartyDetailPage()
    {
        var services = ((App)Application.Current).Host.Services;
        ViewModel = services.GetRequiredService<PartyDetailViewModel>();
        _partyService = services.GetRequiredService<IPartyService>();
        
        ViewModel.PropertyChanged += (s, e) => 
        {
            if (e.PropertyName == nameof(ViewModel.Party))
            {
                Bindings.Update();
            }
        };

        this.InitializeComponent();
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is Guid partyId)
        {
            await ViewModel.LoadAsync(partyId);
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
        if (ViewModel.Party == null) return;
        
        var dialog = new PartyEditDialog(ViewModel.Party) { XamlRoot = this.XamlRoot };
        var result = await dialog.ShowAsync();
        
        if (result == ContentDialogResult.Primary)
        {
            await _partyService.UpdatePartyAsync(ViewModel.Party);
            await ViewModel.LoadAsync(ViewModel.Party.Id);
        }
    }

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (ViewModel.Party == null) return;

        var dialog = new ContentDialog
        {
            Title = "Delete Party?",
            Content = $"Are you sure you want to delete {ViewModel.Party.Name}? This cannot be easily undone.",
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
