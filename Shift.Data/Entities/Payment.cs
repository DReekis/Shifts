using System;
using System.Collections.Generic;
using Shift.Core.Models;

namespace Shift.Data.Entities;

public class Payment : BaseEntity
{
    public Guid BusinessId { get; set; }
    public Guid PartyId { get; set; }
    public Guid MoneyAccountId { get; set; }
    public DateTimeOffset Date { get; set; }
    public DocumentType Type { get; set; } // Payment or Receipt
    public string? Number { get; set; }
    public decimal TotalAmount { get; set; }
    
    public List<PaymentAllocation> Allocations { get; set; } = new();
}
