using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Extensions.DependencyInjection;
using Shift.Core.Models;
using Shift.Core.Services;
using Shift.Core.ViewModels;

namespace Shift.App.Views;

public sealed partial class PartiesPage : Page
{
    public PartiesViewModel ViewModel { get; }
    private readonly IBusinessContext _businessContext;
    private readonly IPartyService _partyService;

    public PartiesPage()
    {
        var services = ((App)Application.Current).Host.Services;
        ViewModel = services.GetRequiredService<PartiesViewModel>();
        _businessContext = services.GetRequiredService<IBusinessContext>();
        _partyService = services.GetRequiredService<IPartyService>();
        
        this.InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        await ViewModel.LoadAsync();
    }

    private async void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var newParty = new PartyModel { BusinessId = _businessContext.ActiveBusinessId ?? Guid.Empty };
        var dialog = new PartyEditDialog(newParty) { XamlRoot = this.XamlRoot };
        
        var result = await dialog.ShowAsync();
        if (result == ContentDialogResult.Primary && !string.IsNullOrWhiteSpace(newParty.Name))
        {
            await _partyService.CreatePartyAsync(newParty);
            await ViewModel.LoadAsync();
        }
    }

    private void ListView_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is PartyModel party)
        {
            Frame.Navigate(typeof(PartyDetailPage), party.Id);
        }
    }
}
