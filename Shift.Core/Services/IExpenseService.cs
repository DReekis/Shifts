using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Shift.Core.Models;

namespace Shift.Core.Services;

public interface IExpenseService
{
    Task<List<ExpenseCategoryModel>> GetCategoriesAsync(Guid businessId);
    Task<ExpenseCategoryModel> SaveCategoryAsync(Guid businessId, string name);
    Task DeleteCategoryAsync(Guid id);
    
    Task<List<ExpenseModel>> GetExpensesAsync(Guid businessId);
    Task SaveExpenseAsync(Guid businessId, Guid categoryId, Guid moneyAccountId, DateTimeOffset date, decimal amount, string notes);
}
