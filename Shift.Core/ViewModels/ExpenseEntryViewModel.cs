using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Core.ViewModels;

public partial class ExpenseEntryViewModel : ObservableObject
{
    private readonly IExpenseService _expenseService;
    private readonly IPaymentService _paymentService;
    private readonly IBusinessContext _businessContext;

    [ObservableProperty]
    private ObservableCollection<ExpenseCategoryModel> _availableCategories = new();
    
    [ObservableProperty]
    private ExpenseCategoryModel? _selectedCategory;

    [ObservableProperty]
    private ObservableCollection<MoneyAccountModel> _availableAccounts = new();

    [ObservableProperty]
    private MoneyAccountModel? _selectedAccount;
    
    [ObservableProperty]
    private DateTimeOffset _expenseDate = DateTimeOffset.Now;
    
    [ObservableProperty]
    private double _amount;
    
    [ObservableProperty]
    private string _notes = string.Empty;

    public ExpenseEntryViewModel(
        IExpenseService expenseService, 
        IPaymentService paymentService,
        IBusinessContext businessContext)
    {
        _expenseService = expenseService;
        _paymentService = paymentService;
        _businessContext = businessContext;
    }

    public async Task InitializeAsync()
    {
        var businessId = _businessContext.ActiveBusinessId ?? Guid.Empty;
        
        var categories = await _expenseService.GetCategoriesAsync(businessId);
        AvailableCategories.Clear();
        foreach (var c in categories) AvailableCategories.Add(c);

        var accounts = await _paymentService.GetMoneyAccountsAsync(businessId);
        AvailableAccounts.Clear();
        foreach (var a in accounts) AvailableAccounts.Add(a);
        
        SelectedAccount = AvailableAccounts.FirstOrDefault();
        SelectedCategory = AvailableCategories.FirstOrDefault();
    }

    public async Task<bool> SaveExpenseAsync()
    {
        var businessId = _businessContext.ActiveBusinessId ?? Guid.Empty;
        if (businessId == Guid.Empty || SelectedCategory == null || SelectedAccount == null || Amount <= 0) 
            return false;
            
        await _expenseService.SaveExpenseAsync(
            businessId,
            SelectedCategory.Id,
            SelectedAccount.Id,
            ExpenseDate,
            (decimal)Amount,
            Notes
        );
        
        return true;
    }
}
