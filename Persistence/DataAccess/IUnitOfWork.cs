namespace exam_system.Persistence.DataAccess;

public interface IUnitOfWork : IDisposable
{
    bool HasActiveTransaction { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    // Transaction contract for multi-step commands (used by the orchestrator pipeline behavior):
    // Begin once at the outermost request, each step may call SaveChangesAsync (sent to the database,
    // not yet permanent), then Commit on success or Rollback on any failure.
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
