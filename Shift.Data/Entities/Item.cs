using System;
using System.Collections.Generic;
using Shift.Core.Models;

namespace Shift.Data.Entities;

public class Item : BaseEntity
{
    public Guid BusinessId { get; set; }
    public string Name { get; set; } = string.Empty;
    public ItemBehavior Behavior { get; set; }
    public string BaseUnit { get; set; } = string.Empty;
    public decimal LowStockThreshold { get; set; }
    public string HSN { get; set; } = string.Empty;
    public decimal GstRate { get; set; }
    
    // JSON mapping in EF Core 8 SQLite
    public List<UnitConversion> Conversions { get; set; } = new();
}

public class UnitConversion
{
    public string TargetUnit { get; set; } = string.Empty;
    public double Multiplier { get; set; } = 1.0;
}
