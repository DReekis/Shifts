using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Core.ViewModels;

public partial class PartiesViewModel : ObservableObject
{
    private readonly IPartyService _partyService;
    private readonly IBusinessContext _businessContext;
    
    private List<PartyModel> _allParties = new();

    [ObservableProperty]
    private ObservableCollection<PartyModel> _filteredParties = new();
    
    [ObservableProperty]
    private string _searchQuery = string.Empty;

    public PartiesViewModel(IPartyService partyService, IBusinessContext businessContext)
    {
        _partyService = partyService;
        _businessContext = businessContext;
    }

    public async Task LoadAsync()
    {
        if (_businessContext.ActiveBusinessId.HasValue)
        {
            _allParties = await _partyService.GetPartiesAsync(_businessContext.ActiveBusinessId.Value);
            FilterParties();
        }
    }

    partial void OnSearchQueryChanged(string value)
    {
        FilterParties();
    }

    private void FilterParties()
    {
        FilteredParties.Clear();
        
        var query = SearchQuery?.ToLowerInvariant() ?? "";
        
        var results = string.IsNullOrWhiteSpace(query)
            ? _allParties
            : _allParties.Where(p => 
                p.Name.ToLowerInvariant().Contains(query) || 
                (p.Phone != null && p.Phone.Contains(query)));
                
        foreach (var p in results)
        {
            FilteredParties.Add(p);
        }
    }
}
