using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Shift.Core.Models;
using Shift.Core.Services;
using Shift.Data.Entities;

namespace Shift.Data.Services;

public class ExpenseService : IExpenseService
{
    private readonly AppDbContext _context;
    private readonly INumberSeriesService _numberSeriesService;

    public ExpenseService(AppDbContext context, INumberSeriesService numberSeriesService)
    {
        _context = context;
        _numberSeriesService = numberSeriesService;
    }

    public async Task<List<ExpenseCategoryModel>> GetCategoriesAsync(Guid businessId)
    {
        var categories = await _context.ExpenseCategories
            .Where(c => c.BusinessId == businessId)
            .OrderBy(c => c.Name)
            .ToListAsync();
            
        return categories.Select(c => new ExpenseCategoryModel { Id = c.Id, Name = c.Name }).ToList();
    }

    public async Task<ExpenseCategoryModel> SaveCategoryAsync(Guid businessId, string name)
    {
        var entity = new ExpenseCategory { Id = Guid.NewGuid(), BusinessId = businessId, Name = name };
        _context.ExpenseCategories.Add(entity);
        await _context.SaveChangesAsync();
        return new ExpenseCategoryModel { Id = entity.Id, Name = entity.Name };
    }

    public async Task DeleteCategoryAsync(Guid id)
    {
        var entity = await _context.ExpenseCategories.FindAsync(id);
        if (entity != null)
        {
            _context.ExpenseCategories.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<ExpenseModel>> GetExpensesAsync(Guid businessId)
    {
        var expenses = await _context.Expenses
            .Where(e => e.BusinessId == businessId)
            .OrderByDescending(e => e.Date)
            .ToListAsync();
            
        var categoryIds = expenses.Select(e => e.ExpenseCategoryId).Distinct().ToList();
        var accountIds = expenses.Select(e => e.MoneyAccountId).Distinct().ToList();
        
        var categories = await _context.ExpenseCategories.Where(c => categoryIds.Contains(c.Id)).ToDictionaryAsync(c => c.Id, c => c.Name);
        var accounts = await _context.MoneyAccounts.Where(m => accountIds.Contains(m.Id)).ToDictionaryAsync(m => m.Id, m => m.Name);

        return expenses.Select(e => new ExpenseModel
        {
            Id = e.Id,
            Date = e.Date,
            Number = e.Number,
            CategoryName = categories.GetValueOrDefault(e.ExpenseCategoryId, "Unknown"),
            AccountName = accounts.GetValueOrDefault(e.MoneyAccountId, "Unknown"),
            Amount = e.Amount,
            Notes = e.Notes
        }).ToList();
    }

    public async Task SaveExpenseAsync(Guid businessId, Guid categoryId, Guid moneyAccountId, DateTimeOffset date, decimal amount, string notes)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

            var number = await _numberSeriesService.GetNextNumberAsync(businessId, DocumentType.Expense);
            var expenseId = Guid.NewGuid();

            var expense = new Expense
            {
                Id = expenseId,
                BusinessId = businessId,
                ExpenseCategoryId = categoryId,
                MoneyAccountId = moneyAccountId,
                Date = date,
                Number = number,
                Amount = amount,
                Notes = notes
            };
            
            _context.Expenses.Add(expense);

            // Expense reduces Money Account balance, so it's a negative amount in MoneyLedger.
            _context.MoneyLedgers.Add(new MoneyLedger
            {
                Id = Guid.NewGuid(),
                BusinessId = businessId,
                MoneyAccountId = moneyAccountId,
                DocumentId = expenseId,
                Date = date,
                Amount = -amount 
            });
            
            // NO PartyLedger and NO Inventory updates per the strict guardrail!

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        });
    }
}
