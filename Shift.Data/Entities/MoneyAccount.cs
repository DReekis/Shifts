using System;

namespace Shift.Data.Entities;

public class MoneyAccount : BaseEntity
{
    public Guid BusinessId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = "Cash"; // Cash, Bank, UPI
}
