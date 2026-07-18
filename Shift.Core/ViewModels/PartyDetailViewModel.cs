using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Core.ViewModels;

public partial class PartyDetailViewModel : ObservableObject
{
    private readonly IPartyService _partyService;
    
    [ObservableProperty]
    private PartyModel? _party;

    public PartyDetailViewModel(IPartyService partyService)
    {
        _partyService = partyService;
    }

    public async Task LoadAsync(Guid partyId)
    {
        Party = await _partyService.GetPartyByIdAsync(partyId);
    }
    
    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Party != null)
        {
            await _partyService.DeletePartyAsync(Party.Id);
            Party = null;
        }
    }
}
