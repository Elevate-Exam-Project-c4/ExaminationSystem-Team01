using exam_system.Common.Interfaces;
using exam_system.Domain.Common;
using Microsoft.EntityFrameworkCore;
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
        private void ApplyAuditInformation(DbContext? context)
        {
            if (context == null)
                return;

            var entries = context.ChangeTracker
                .Entries<BaseEntity>();

            var currentUserId = _currentUserService.UserId;
            var currentTime = DateTime.UtcNow;

            foreach (var entry in entries)
            {
                switch (entry.State)
                {
                    case EntityState.Added:

                        entry.Entity.CreatedAt = currentTime;
                        entry.Entity.CreatedBy = currentUserId;

                        entry.Entity.IsDeleted = false;

                        break;

                    case EntityState.Modified:

                        entry.Entity.UpdatedAt = currentTime;
                        entry.Entity.UpdatedBy = currentUserId;

                        entry.Property(x => x.CreatedAt).IsModified = false;
                        entry.Property(x => x.CreatedBy).IsModified = false;

                        break;

                    case EntityState.Deleted:

                        entry.State = EntityState.Modified;

                        entry.Entity.IsDeleted = true;
                        entry.Entity.DeletedAt = currentTime;
                        entry.Entity.DeletedBy = currentUserId;

                        break;
                }
            }
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            ApplyAuditInformation(eventData.Context);

            return base.SavingChangesAsync(
                eventData,
                result,
                cancellationToken
            );
        }
    }
}
