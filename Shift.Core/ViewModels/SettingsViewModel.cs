using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Core.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly INumberSeriesService _numberSeriesService;
    private readonly IBusinessContext _businessContext;

    [ObservableProperty]
    private ObservableCollection<NumberSeriesModel> _series = new();

    public SettingsViewModel(INumberSeriesService numberSeriesService, IBusinessContext businessContext)
    {
        _numberSeriesService = numberSeriesService;
        _businessContext = businessContext;
        _businessContext.ActiveBusinessChanged += OnBusinessChanged;
    }

    private async void OnBusinessChanged(object? sender, EventArgs e)
    {
        await LoadDataAsync();
    }

    public async Task LoadDataAsync()
    {
        var businessId = _businessContext.ActiveBusinessId;
        if (businessId.HasValue)
        {
            var list = await _numberSeriesService.GetAllSeriesAsync(businessId.Value);
            Series.Clear();
            foreach (var item in list)
            {
                Series.Add(item);
            }
        }
    }

    [RelayCommand]
    private async Task SaveSeriesAsync(NumberSeriesModel model)
    {
        if (model != null)
        {
            await _numberSeriesService.UpdateSeriesAsync(model);
        }
    }
}
