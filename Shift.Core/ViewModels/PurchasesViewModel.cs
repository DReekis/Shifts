using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Core.ViewModels;

public partial class PurchasesViewModel : ObservableObject
{
    private readonly IPurchaseService _purchaseService;
    private readonly IBusinessContext _businessContext;
    
    [ObservableProperty]
    private ObservableCollection<PurchaseModel> _purchases = new();

    public PurchasesViewModel(IPurchaseService purchaseService, IBusinessContext businessContext)
    {
        _purchaseService = purchaseService;
        _businessContext = businessContext;
    }

    public async Task LoadAsync()
    {
        if (_businessContext.ActiveBusinessId.HasValue)
        {
            var list = await _purchaseService.GetPurchasesAsync(_businessContext.ActiveBusinessId.Value);
            Purchases.Clear();
            foreach (var p in list) Purchases.Add(p);
        }
    }
}
