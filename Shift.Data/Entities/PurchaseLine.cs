using System;

namespace Shift.Data.Entities;

public class PurchaseLine : BaseEntity
{
    public Guid PurchaseId { get; set; }
    public Guid ItemId { get; set; }
    public decimal Quantity { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public decimal Amount { get; set; }
    public decimal CgstAmount { get; set; }
    public decimal SgstAmount { get; set; }
    public decimal IgstAmount { get; set; }
    
    public Purchase? Purchase { get; set; }
}
