using System;
using Shift.Core.Models;

namespace Shift.Data.Entities;

public class NumberSeries : BaseEntity
{
    public Guid BusinessId { get; set; }
    public DocumentType DocumentType { get; set; }
    public Guid? FinancialYearId { get; set; }
    public string? Prefix { get; set; }
    public string? Suffix { get; set; }
    public int CurrentNumber { get; set; }
}
