using System;

namespace Shift.Data.Entities;

public class Business : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? GSTIN { get; set; }
    public string? Address { get; set; }
    public DateTime FinancialYearStartDate { get; set; }
}
