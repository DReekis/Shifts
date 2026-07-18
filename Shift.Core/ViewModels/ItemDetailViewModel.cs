using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Core.ViewModels;

public partial class ItemDetailViewModel : ObservableObject
{
    private readonly IItemService _itemService;
    
    [ObservableProperty]
    private ItemModel? _item;

    public ItemDetailViewModel(IItemService itemService)
    {
        _itemService = itemService;
    }

    public async Task LoadAsync(Guid itemId)
    {
        Item = await _itemService.GetItemByIdAsync(itemId);
    }
    
    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Item != null)
        {
            await _itemService.DeleteItemAsync(Item.Id);
            Item = null;
        }
    }
}
