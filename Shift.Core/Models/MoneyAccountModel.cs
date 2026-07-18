using System;

namespace Shift.Core.Models;

public class MoneyAccountModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal RunningBalance { get; set; }
    
    public string DisplayText => $"{Name} (Bal: {RunningBalance:0.00})";
}
