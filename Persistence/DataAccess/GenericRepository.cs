using exam_system.Domain.Common;
using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence.DataAccess;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    // System-managed columns that SaveInclude refuses to write.
    private static readonly HashSet<string> ProtectedProperties = new()
    {
        nameof(BaseEntity.Id),
        nameof(BaseEntity.CreatedAt),
        nameof(BaseEntity.CreatedBy),
        nameof(BaseEntity.IsDeleted),
        nameof(BaseEntity.DeletedAt),
        nameof(BaseEntity.DeletedBy)
    };

    private readonly AppDbContext _context;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
    }

    public IQueryable<T> GetAll() => _context.Set<T>();

    public IQueryable<T> GetAllAsNoTracking() => _context.Set<T>().AsNoTracking();

    // A query, not FindAsync: FindAsync returns an already-tracked instance without asking the database,
    // so it could hand back a row soft-deleted earlier in the same context. A query always applies the filter.
    public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.Set<T>().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public void Add(T entity) => _context.Set<T>().Add(entity);
    public void AddRange(IEnumerable<T> entities) => _context.Set<T>().AddRange(entities);

    public void Update(T entity) => _context.Set<T>().Update(entity);

    public void Delete(T entity) => _context.Set<T>().Remove(entity);
    public void DeleteRange(IEnumerable<T> entities) => _context.Set<T>().RemoveRange(entities);

    public void SaveInclude(T entity, params string[] includedProperties)
    {
        if (includedProperties.Length == 0)
            throw new ArgumentException("Specify at least one property to save.", nameof(includedProperties));

        var blocked = includedProperties.FirstOrDefault(ProtectedProperties.Contains);
        if (blocked is not null)
            throw new ArgumentException(
                $"'{blocked}' is managed by the system and cannot be saved this way.", nameof(includedProperties));

        // Reuse the instance this context already tracks for the Id; otherwise attach the stub as Unchanged.
        var entry = _context.ChangeTracker.Entries<T>().FirstOrDefault(e => e.Entity.Id == entity.Id)
                    ?? _context.Attach(entity);

        foreach (var name in includedProperties)
        {
            var property = typeof(T).GetProperty(name)
                ?? throw new ArgumentException(
                    $"'{name}' is not a property of {typeof(T).Name}.", nameof(includedProperties));

            entry.Property(name).CurrentValue = property.GetValue(entity);   // copy the new value in
            entry.Property(name).IsModified = true;                          // and flag only this column
        }
    }
}
