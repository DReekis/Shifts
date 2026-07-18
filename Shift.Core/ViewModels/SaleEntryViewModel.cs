using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Core.ViewModels;

public partial class SaleEntryViewModel : ObservableObject
{
    private readonly ISaleService _saleService;
    private readonly IBusinessContext _businessContext;
    private readonly IPartyService _partyService;
    private readonly IItemService _itemService;

    [ObservableProperty]
    private SaleModel _sale;
    
    [ObservableProperty]
    private ObservableCollection<PartyModel> _availableParties = new();
    
    [ObservableProperty]
    private ObservableCollection<ItemModel> _availableItems = new();
    
    [ObservableProperty]
    private PartyModel? _selectedParty;

    public SaleEntryViewModel(
        ISaleService saleService, 
        IBusinessContext businessContext,
        IPartyService partyService,
        IItemService itemService)
    {
        _saleService = saleService;
        _businessContext = businessContext;
        _partyService = partyService;
        _itemService = itemService;
        
        _sale = new SaleModel { BusinessId = _businessContext.ActiveBusinessId ?? Guid.Empty };
        _sale.Lines.Add(new TransactionLineModel());
    }

    public async Task InitializeAsync(Guid? existingSaleId = null)
    {
        var businessId = _businessContext.ActiveBusinessId ?? Guid.Empty;
        var parties = await _partyService.GetPartiesAsync(businessId);
        var items = await _itemService.GetItemsAsync(businessId);
        
        AvailableParties.Clear();
        foreach (var p in parties) AvailableParties.Add(p);
        
        AvailableItems.Clear();
        foreach (var i in items) AvailableItems.Add(i);

        if (existingSaleId.HasValue)
        {
            var loaded = await _saleService.GetSaleByIdAsync(existingSaleId.Value);
            if (loaded != null)
            {
                Sale = loaded;
                SelectedParty = AvailableParties.FirstOrDefault(p => p.Id == Sale.PartyId);
                foreach (var line in Sale.Lines)
                {
                    line.PropertyChanged += Line_PropertyChanged;
                }
                EnsureEmptyRow();
            }
        }
        else
        {
            Sale.Lines[0].PropertyChanged += Line_PropertyChanged;
        }
    }

    partial void OnSelectedPartyChanged(PartyModel? value)
    {
        if (value != null)
        {
            Sale.PartyId = value.Id;
            Sale.PartyName = value.Name;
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
        if (Sale.Lines.Count == 0 || Sale.Lines.Last().ItemId != Guid.Empty)
        {
            var newLine = new TransactionLineModel();
            newLine.PropertyChanged += Line_PropertyChanged;
            Sale.Lines.Add(newLine);
        }
    }

    public void RemoveEmptyLinesBeforeSave()
    {
        var empties = Sale.Lines.Where(l => l.ItemId == Guid.Empty).ToList();
        foreach (var e in empties)
        {
            Sale.Lines.Remove(e);
        }
    }

    [RelayCommand]
    public async Task SaveDraftAsync()
    {
        RemoveEmptyLinesBeforeSave();
        if (Sale.Lines.Count == 0 || Sale.PartyId == Guid.Empty) return;

        Sale = await _saleService.SaveDraftAsync(Sale);
        EnsureEmptyRow();
    }
    
    public async Task<System.Collections.Generic.List<string>> CheckOversellAsync()
    {
        RemoveEmptyLinesBeforeSave();
        return await _saleService.CheckOversoldItemsAsync(Sale);
    }

    [RelayCommand]
    public async Task ConfirmAsync()
    {
        await SaveDraftAsync();
        if (Sale.Status == DocumentStatus.Draft)
        {
            await _saleService.ConfirmAsync(Sale.Id);
            var reloaded = await _saleService.GetSaleByIdAsync(Sale.Id);
            if (reloaded != null)
            {
                Sale = reloaded;
                EnsureEmptyRow();
            }
        }
    }
}
