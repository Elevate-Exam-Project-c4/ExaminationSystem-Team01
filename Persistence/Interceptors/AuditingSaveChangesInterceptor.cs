using exam_system.Common.Audit;
using exam_system.Common.Interfaces;
using exam_system.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace exam_system.Persistence.Interceptors
{
    public class AuditingSaveChangesInterceptor : SaveChangesInterceptor
    {
        private readonly ICurrentUserService _currentUserService;
        public AuditingSaveChangesInterceptor(ICurrentUserService currentUserService)
        {
            _currentUserService = currentUserService;
        }

        public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData, InterceptionResult<int> result)
        {
            ApplyAudit(eventData.Context);
            return base.SavingChanges(eventData, result);
        }
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            ApplyAudit(eventData.Context);

            return base.SavingChangesAsync(
                eventData,
                result,
                cancellationToken
            );
        }

        private void ApplyAudit(DbContext? context)
        {
            if (context is null)
                return;

            var now = DateTime.UtcNow;
            var actor = _currentUserService.UserId ?? AuditActors.System;

            // ToList(): entry states are changed inside the loop.
            foreach (var entry in context.ChangeTracker.Entries().ToList())
            {
                if (entry.State == EntityState.Deleted)
                {
                    ApplyDelete(entry, now, actor);
                    continue;
                }

                if (entry.Entity is not AuditableEntity auditable)
                    continue;

                if (entry.State == EntityState.Added)
                {
                    auditable.CreatedAt = now;
                    auditable.CreatedBy = actor;
                    auditable.UpdatedAt = now;      // UpdatedAt is NOT NULL in the schema
                    auditable.UpdatedBy = actor;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Property(nameof(AuditableEntity.UpdatedAt)).CurrentValue = now;
                    entry.Property(nameof(AuditableEntity.UpdatedBy)).CurrentValue = actor;

                    // Creation facts never change, even after a full Update(entity).
                    entry.Property(nameof(AuditableEntity.CreatedAt)).IsModified = false;
                    entry.Property(nameof(AuditableEntity.CreatedBy)).IsModified = false;
                }
            }
        }

        private static void ApplyDelete(EntityEntry entry, DateTime now, string actor)
        {
            // Snapshots inherit AuditableEntity only (no soft delete), so any audited row that is not
            // ISoftDeletable is protected: it is never deleted, hard or soft.
            var isProtected = entry.Entity is IImmutable
            || (entry.Entity is AuditableEntity && entry.Entity is not ISoftDeletable);

            if (isProtected)
                throw new InvalidOperationException(
                    $"{entry.Metadata.ClrType.Name} rows are protected and cannot be deleted.");

            // Not domain data (for example Identity link tables): leave the delete alone.
            if (entry.Entity is not ISoftDeletable)
                return;

            // Soft delete: touch only the deletion columns. Going through Unchanged avoids
            // marking every column modified.
            entry.State = EntityState.Unchanged;
            entry.Property(nameof(ISoftDeletable.IsDeleted)).CurrentValue = true;
            entry.Property(nameof(ISoftDeletable.DeletedAt)).CurrentValue = now;
            entry.Property(nameof(ISoftDeletable.DeletedBy)).CurrentValue = actor;
        }
    }
}
