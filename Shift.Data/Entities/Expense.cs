using System;

namespace Shift.Data.Entities;

public class Expense : BaseEntity
{
    public Guid BusinessId { get; set; }
    public Guid ExpenseCategoryId { get; set; }
    public Guid MoneyAccountId { get; set; }
    public DateTimeOffset Date { get; set; }
    public string Number { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Notes { get; set; } = string.Empty;
}
