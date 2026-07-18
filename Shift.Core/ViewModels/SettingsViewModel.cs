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
    private readonly IExpenseService _expenseService;

    [ObservableProperty]
    private ObservableCollection<NumberSeriesModel> _series = new();
    
    [ObservableProperty]
    private ObservableCollection<ExpenseCategoryModel> _expenseCategories = new();

    [ObservableProperty]
    private string _newCategoryName = string.Empty;

    public SettingsViewModel(INumberSeriesService numberSeriesService, IBusinessContext businessContext, IExpenseService expenseService)
    {
        _numberSeriesService = numberSeriesService;
        _businessContext = businessContext;
        _expenseService = expenseService;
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
            
            var categories = await _expenseService.GetCategoriesAsync(businessId.Value);
            ExpenseCategories.Clear();
            foreach(var cat in categories)
            {
                ExpenseCategories.Add(cat);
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

    [RelayCommand]
    private async Task AddCategoryAsync()
    {
        var businessId = _businessContext.ActiveBusinessId;
        if (businessId.HasValue && !string.IsNullOrWhiteSpace(NewCategoryName))
        {
            var category = await _expenseService.SaveCategoryAsync(businessId.Value, NewCategoryName);
            ExpenseCategories.Add(category);
            NewCategoryName = string.Empty;
        }
    }

    [RelayCommand]
    private async Task DeleteCategoryAsync(ExpenseCategoryModel model)
    {
        if (model != null)
        {
            await _expenseService.DeleteCategoryAsync(model.Id);
            ExpenseCategories.Remove(model);
        }
    }
}
