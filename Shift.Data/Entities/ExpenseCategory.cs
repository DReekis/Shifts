using System;

namespace Shift.Data.Entities;

public class ExpenseCategory : BaseEntity
{
    public Guid BusinessId { get; set; }
    public string Name { get; set; } = string.Empty;
}
