using System;

namespace Shift.Data.Entities;

public class AuditEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string EntityName { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string ChangedFields { get; set; } = string.Empty;
    public string? ChangedBy { get; set; }
    public DateTime ChangedAtUtc { get; set; }
}
