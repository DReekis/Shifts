using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Core.ViewModels;

public partial class PurchaseEntryViewModel : ObservableObject
{
    private readonly IPurchaseService _purchaseService;
    private readonly IBusinessContext _businessContext;
    private readonly IPartyService _partyService;
    private readonly IItemService _itemService;

    [ObservableProperty]
    private PurchaseModel _purchase;
    
    [ObservableProperty]
    private ObservableCollection<PartyModel> _availableParties = new();
    
    [ObservableProperty]
    private ObservableCollection<ItemModel> _availableItems = new();
    
    [ObservableProperty]
    private PartyModel? _selectedParty;

    public PurchaseEntryViewModel(
        IPurchaseService purchaseService, 
        IBusinessContext businessContext,
        IPartyService partyService,
        IItemService itemService)
    {
        _purchaseService = purchaseService;
        _businessContext = businessContext;
        _partyService = partyService;
        _itemService = itemService;
        
        _purchase = new PurchaseModel { BusinessId = _businessContext.ActiveBusinessId ?? Guid.Empty };
        _purchase.Lines.Add(new TransactionLineModel());
    }

    public async Task InitializeAsync(Guid? existingPurchaseId = null)
    {
        var businessId = _businessContext.ActiveBusinessId ?? Guid.Empty;
        var parties = await _partyService.GetPartiesAsync(businessId);
        var items = await _itemService.GetItemsAsync(businessId);
        
        AvailableParties.Clear();
        foreach (var p in parties) AvailableParties.Add(p);
        
        AvailableItems.Clear();
        foreach (var i in items) AvailableItems.Add(i);

        if (existingPurchaseId.HasValue)
        {
            var loaded = await _purchaseService.GetPurchaseByIdAsync(existingPurchaseId.Value);
            if (loaded != null)
            {
                Purchase = loaded;
                SelectedParty = AvailableParties.FirstOrDefault(p => p.Id == Purchase.PartyId);
                foreach (var line in Purchase.Lines)
                {
                    line.PropertyChanged += Line_PropertyChanged;
                }
                EnsureEmptyRow();
            }
        }
        else
        {
            Purchase.Lines[0].PropertyChanged += Line_PropertyChanged;
        }
    }

    partial void OnSelectedPartyChanged(PartyModel? value)
    {
        if (value != null)
        {
            Purchase.PartyId = value.Id;
            Purchase.PartyName = value.Name;
        }
    }

    private void Line_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TransactionLineModel.ItemId))
        {
            var line = sender as TransactionLineModel;
            if (line != null && line.ItemId != Guid.Empty)
            {
                var item = AvailableItems.FirstOrDefault(i => i.Id == line.ItemId);
                if (item != null)
                {
                    line.ItemName = item.Name;
                    line.UnitName = item.BaseUnit;
                }
                EnsureEmptyRow();
            }
        }
    }

    private void EnsureEmptyRow()
    {
        if (Purchase.Lines.Count == 0 || Purchase.Lines.Last().ItemId != Guid.Empty)
        {
            var newLine = new TransactionLineModel();
            newLine.PropertyChanged += Line_PropertyChanged;
            Purchase.Lines.Add(newLine);
        }
    }

    public void RemoveEmptyLinesBeforeSave()
    {
        var empties = Purchase.Lines.Where(l => l.ItemId == Guid.Empty).ToList();
        foreach (var e in empties)
        {
            Purchase.Lines.Remove(e);
        }
    }

    [RelayCommand]
    public async Task SaveDraftAsync()
    {
        RemoveEmptyLinesBeforeSave();
        if (Purchase.Lines.Count == 0 || Purchase.PartyId == Guid.Empty) return;

        Purchase = await _purchaseService.SaveDraftAsync(Purchase);
        EnsureEmptyRow();
    }

    [RelayCommand]
    public async Task ConfirmAsync()
    {
        await SaveDraftAsync();
        if (Purchase.Status == DocumentStatus.Draft)
        {
            await _purchaseService.ConfirmAsync(Purchase.Id);
            var reloaded = await _purchaseService.GetPurchaseByIdAsync(Purchase.Id);
            if (reloaded != null)
            {
                Purchase = reloaded;
                EnsureEmptyRow();
            }
        }
    }
}
