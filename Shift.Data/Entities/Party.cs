using System;
using System.Collections.Generic;
using Shift.Core.Models;

namespace Shift.Data.Entities;

public class Party : BaseEntity
{
    public Guid BusinessId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string Gstin { get; set; } = string.Empty;
    
    public List<PartyRole> Roles { get; set; } = new();
}
