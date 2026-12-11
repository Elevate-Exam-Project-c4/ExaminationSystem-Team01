using exam_system.Domain.Common;

namespace exam_system.Persistence.DataAccess;

public interface IGenericRepository<T> where T : BaseEntity
{
    /// <summary>Composable tracked query. Filter, project, order and paginate with LINQ so it runs in SQL.</summary>
    IQueryable<T> GetAll();

    /// <summary>Same as GetAll() without change tracking. Use for read-only queries.</summary>
    IQueryable<T> GetAllAsNoTracking();

    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    void Add(T entity);
    void AddRange(IEnumerable<T> entities);

    /// <summary>
    /// Marks EVERY property modified. Prefer editing a tracked entity, or SaveInclude for a partial update.
    /// </summary>
    void Update(T entity);

    /// <summary>
    /// Partial update: persists only the named properties of an entity (tracked or detached stub).
    /// Audit columns are filled by the interceptor.
    /// </summary>
    void SaveInclude(T entity, params string[] includedProperties);

    /// <summary>Soft delete. The interceptor converts it; no physical delete ever reaches the database.</summary>
    void Delete(T entity);
    void DeleteRange(IEnumerable<T> entities);
}
