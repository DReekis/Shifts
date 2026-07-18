using System;

namespace Shift.Data.Entities;

public class PartyLedger : BaseEntity
{
    public Guid BusinessId { get; set; }
    public Guid PartyId { get; set; }
    public Guid DocumentId { get; set; }
    public DateTimeOffset Date { get; set; }
    public decimal Amount { get; set; } // Positive for Credit (Money to Pay), Negative for Debit (Money to Collect)
}
