using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Core.ViewModels;

public partial class ShellViewModel : ObservableObject
{
    private readonly IBusinessService _businessService;
    private readonly IBusinessContext _businessContext;

    [ObservableProperty]
    private ObservableCollection<BusinessModel> _businesses = new();

    [ObservableProperty]
    private BusinessModel? _selectedBusiness;

    public ShellViewModel(IBusinessService businessService, IBusinessContext businessContext)
    {
        _businessService = businessService;
        _businessContext = businessContext;
        _businessContext.ActiveBusinessChanged += OnActiveBusinessChanged;
    }

    public async Task InitializeAsync()
    {
        var list = await _businessService.GetBusinessesAsync();
        Businesses.Clear();
        foreach (var b in list)
            Businesses.Add(b);

        SelectedBusiness = _businessContext.ActiveBusiness;
    }

    partial void OnSelectedBusinessChanged(BusinessModel? value)
    {
        if (value != null && value.Id != _businessContext.ActiveBusinessId)
        {
            _ = _businessContext.SetActiveBusinessAsync(value);
        }
    }

    private void OnActiveBusinessChanged(object? sender, EventArgs e)
    {
        if (_selectedBusiness?.Id != _businessContext.ActiveBusinessId)
        {
            SelectedBusiness = _businessContext.ActiveBusiness;
        }
    }
}
