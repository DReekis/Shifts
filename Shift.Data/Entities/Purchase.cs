using System;
using System.Collections.Generic;
using Shift.Core.Models;

namespace Shift.Data.Entities;

public class Purchase : BaseEntity
{
    public Guid BusinessId { get; set; }
    public Guid PartyId { get; set; }
    public DateTimeOffset Date { get; set; }
    public string? Number { get; set; }
    public DocumentStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public List<PurchaseLine> Lines { get; set; } = new();
    public Party? Party { get; set; }
}
