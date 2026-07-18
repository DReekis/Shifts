using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Core.ViewModels;

public partial class ItemsViewModel : ObservableObject
{
    private readonly IItemService _itemService;
    private readonly IBusinessContext _businessContext;
    
    private List<ItemModel> _allItems = new();

    [ObservableProperty]
    private ObservableCollection<ItemModel> _filteredItems = new();
    
    [ObservableProperty]
    private string _searchQuery = string.Empty;

    public ItemsViewModel(IItemService itemService, IBusinessContext businessContext)
    {
        _itemService = itemService;
        _businessContext = businessContext;
    }

    public async Task LoadAsync()
    {
        if (_businessContext.ActiveBusinessId.HasValue)
        {
            _allItems = await _itemService.GetItemsAsync(_businessContext.ActiveBusinessId.Value);
            FilterItems();
        }
    }

    partial void OnSearchQueryChanged(string value)
    {
        FilterItems();
    }

    private void FilterItems()
    {
        FilteredItems.Clear();
        
        var query = SearchQuery?.ToLowerInvariant() ?? "";
        
        var results = string.IsNullOrWhiteSpace(query)
            ? _allItems
            : _allItems.Where(i => i.Name.ToLowerInvariant().Contains(query));
                
        foreach (var r in results)
        {
            FilteredItems.Add(r);
        }
    }
}
