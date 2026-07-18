using System;

namespace Shift.Data.Entities;

public class MoneyLedger : BaseEntity
{
    public Guid BusinessId { get; set; }
    public Guid MoneyAccountId { get; set; }
    public Guid DocumentId { get; set; } // Links to Payment ID
    public DateTimeOffset Date { get; set; }
    public decimal Amount { get; set; } // Positive for Receipt (Money In), Negative for Payment (Money Out)
}
