using System;

namespace Shift.Data.Entities;

public class PaymentAllocation : BaseEntity
{
    public Guid PaymentId { get; set; }
    public Guid DocumentId { get; set; } // Links to Purchase or Sale ID
    public decimal AmountApplied { get; set; }
}
