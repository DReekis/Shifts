using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Core.ViewModels;

public partial class PaymentEntryViewModel : ObservableObject
{
    private readonly IPaymentService _paymentService;
    private readonly IBusinessContext _businessContext;
    private readonly IPartyService _partyService;

    [ObservableProperty]
    private ObservableCollection<PartyModel> _availableParties = new();
    
    [ObservableProperty]
    private PartyModel? _selectedParty;

    [ObservableProperty]
    private ObservableCollection<MoneyAccountModel> _availableAccounts = new();

    [ObservableProperty]
    private MoneyAccountModel? _selectedAccount;
    
    [ObservableProperty]
    private ObservableCollection<OutstandingDocumentModel> _outstandingDocuments = new();
    
    [ObservableProperty]
    private DateTimeOffset _paymentDate = DateTimeOffset.Now;

    [ObservableProperty]
    private DocumentType _paymentType = DocumentType.Payment; // Default

    // Automatically recalculates when allocations change
    public decimal TotalPaymentAmount => OutstandingDocuments.Sum(d => (decimal)d.AmountToAllocate);

    public PaymentEntryViewModel(
        IPaymentService paymentService, 
        IBusinessContext businessContext,
        IPartyService partyService)
    {
        _paymentService = paymentService;
        _businessContext = businessContext;
        _partyService = partyService;
    }

    public async Task InitializeAsync()
    {
        var businessId = _businessContext.ActiveBusinessId ?? Guid.Empty;
        
        var parties = await _partyService.GetPartiesAsync(businessId);
        AvailableParties.Clear();
        foreach (var p in parties) AvailableParties.Add(p);

        var accounts = await _paymentService.GetMoneyAccountsAsync(businessId);
        AvailableAccounts.Clear();
        foreach (var a in accounts) AvailableAccounts.Add(a);
        
        SelectedAccount = AvailableAccounts.FirstOrDefault();
    }

    partial void OnSelectedPartyChanged(PartyModel? value)
    {
        _ = LoadOutstandingDocumentsAsync(value?.Id);
    }

    private async Task LoadOutstandingDocumentsAsync(Guid? partyId)
    {
        OutstandingDocuments.Clear();
        if (!partyId.HasValue) return;

        var businessId = _businessContext.ActiveBusinessId ?? Guid.Empty;
        var docs = await _paymentService.GetOutstandingDocumentsAsync(businessId, partyId.Value);
        
        foreach (var doc in docs)
        {
            doc.PropertyChanged += (s, e) => 
            {
                if (e.PropertyName == nameof(OutstandingDocumentModel.AmountToAllocate))
                {
                    OnPropertyChanged(nameof(TotalPaymentAmount));
                }
            };
            OutstandingDocuments.Add(doc);
        }
        
        // Auto-detect Payment or Receipt based on what is owed
        if (docs.Any())
        {
            // If they are mostly purchases, it's a payment. If mostly sales, it's a receipt.
            var purchaseTotal = docs.Where(d => d.Type == DocumentType.Purchase).Sum(d => d.RemainingAmount);
            var saleTotal = docs.Where(d => d.Type == DocumentType.Sale).Sum(d => d.RemainingAmount);
            
            PaymentType = purchaseTotal >= saleTotal ? DocumentType.Payment : DocumentType.Receipt;
        }
    }

    [RelayCommand]
    public async Task ConfirmPaymentAsync()
    {
        var businessId = _businessContext.ActiveBusinessId ?? Guid.Empty;
        if (businessId == Guid.Empty || SelectedParty == null || SelectedAccount == null) return;
        
        if (TotalPaymentAmount <= 0) return;

        await _paymentService.SavePaymentAsync(
            businessId,
            SelectedParty.Id,
            SelectedAccount.Id,
            PaymentType,
            PaymentDate,
            OutstandingDocuments.ToList()
        );

        // Reload to show updated balances
        await LoadOutstandingDocumentsAsync(SelectedParty.Id);
        
        // Reload money accounts to update balance
        var accounts = await _paymentService.GetMoneyAccountsAsync(businessId);
        AvailableAccounts.Clear();
        foreach (var a in accounts) AvailableAccounts.Add(a);
        SelectedAccount = AvailableAccounts.FirstOrDefault(a => a.Id == SelectedAccount?.Id);
    }
}
