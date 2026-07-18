using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Core.ViewModels;

public partial class ExpensesViewModel : ObservableObject
{
    private readonly IExpenseService _expenseService;
    private readonly IBusinessContext _businessContext;

    public ObservableCollection<ExpenseModel> Expenses { get; } = new();

    public ExpensesViewModel(IExpenseService expenseService, IBusinessContext businessContext)
    {
        _expenseService = expenseService;
        _businessContext = businessContext;
    }

    public async Task LoadExpensesAsync()
    {
        Expenses.Clear();
        var businessId = _businessContext.ActiveBusinessId;
        if (businessId.HasValue)
        {
            var expenses = await _expenseService.GetExpensesAsync(businessId.Value);
            foreach (var expense in expenses)
            {
                Expenses.Add(expense);
            }
        }
    }
}
