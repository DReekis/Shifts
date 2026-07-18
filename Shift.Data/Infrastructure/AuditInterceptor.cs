using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Shift.Data.Entities;

namespace Shift.Data.Infrastructure;

public class AuditInterceptor : SaveChangesInterceptor
{
    private const string SystemUser = "System";

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        BeforeSave(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        BeforeSave(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void BeforeSave(DbContext? context)
    {
        if (context == null) return;

        var entries = context.ChangeTracker.Entries<BaseEntity>().ToList();
        var now = DateTime.UtcNow;

        var auditEntries = new List<AuditEntry>();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedBy = SystemUser;
                entry.Entity.CreatedAtUtc = now;
                entry.Entity.ModifiedBy = SystemUser;
                entry.Entity.ModifiedAtUtc = now;
                entry.Entity.RowVersion = 1;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.ModifiedBy = SystemUser;
                entry.Entity.ModifiedAtUtc = now;
                entry.Entity.RowVersion++;

                var changedFields = entry.Properties
                    .Where(p => p.IsModified && p.Metadata.Name != nameof(BaseEntity.ModifiedAtUtc) && p.Metadata.Name != nameof(BaseEntity.ModifiedBy) && p.Metadata.Name != nameof(BaseEntity.RowVersion))
                    .ToDictionary(p => p.Metadata.Name, p => new { Original = p.OriginalValue, Current = p.CurrentValue });

                if (changedFields.Any())
                {
                    auditEntries.Add(new AuditEntry
                    {
                        EntityName = entry.Entity.GetType().Name,
                        EntityId = entry.Entity.Id.ToString(),
                        Action = "Update",
                        ChangedFields = JsonSerializer.Serialize(changedFields),
                        ChangedBy = SystemUser,
                        ChangedAtUtc = now
                    });
                }
            }
            else if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.ModifiedBy = SystemUser;
                entry.Entity.ModifiedAtUtc = now;
                entry.Entity.RowVersion++;

                auditEntries.Add(new AuditEntry
                {
                    EntityName = entry.Entity.GetType().Name,
                    EntityId = entry.Entity.Id.ToString(),
                    Action = "SoftDelete",
                    ChangedFields = "{}",
                    ChangedBy = SystemUser,
                    ChangedAtUtc = now
                });
            }
        }

        if (auditEntries.Any())
        {
            context.Set<AuditEntry>().AddRange(auditEntries);
        }
    }
}
