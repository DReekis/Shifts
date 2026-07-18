using System;

namespace Shift.Core.Models;

public class BusinessModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? GSTIN { get; set; }
    public string? Address { get; set; }
    public DateTime FinancialYearStartDate { get; set; }
}
