using System;

namespace Shift.Core.Models;

public class ExpenseModel
{
    public Guid Id { get; set; }
    public DateTimeOffset Date { get; set; }
    public string Number { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Notes { get; set; } = string.Empty;
    
    public string DateDisplay => Date.ToString("dd MMM yyyy");
}
