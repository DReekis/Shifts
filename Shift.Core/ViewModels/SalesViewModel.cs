using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Core.ViewModels;

public partial class SalesViewModel : ObservableObject
{
    private readonly ISaleService _saleService;
    private readonly IBusinessContext _businessContext;

    public ObservableCollection<SaleModel> Sales { get; } = new();

    public SalesViewModel(ISaleService saleService, IBusinessContext businessContext)
    {
        _saleService = saleService;
        _businessContext = businessContext;
    }

    public async Task LoadSalesAsync()
    {
        Sales.Clear();
        var businessId = _businessContext.ActiveBusinessId;
        if (businessId.HasValue)
        {
            var sales = await _saleService.GetSalesAsync(businessId.Value);
            foreach (var sale in sales)
            {
                Sales.Add(sale);
            }
        }
    }
}
