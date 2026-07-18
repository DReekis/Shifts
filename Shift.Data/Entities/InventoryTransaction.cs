using System;

namespace Shift.Data.Entities;

public class InventoryTransaction : BaseEntity
{
    public Guid BusinessId { get; set; }
    public Guid ItemId { get; set; }
    public Guid DocumentId { get; set; }
    public DateTimeOffset Date { get; set; }
    public decimal Quantity { get; set; } // Positive for stock in (Purchase), negative for stock out (Sale)
    public decimal Value { get; set; } // Monetary value (cost basis) of the transaction
}
