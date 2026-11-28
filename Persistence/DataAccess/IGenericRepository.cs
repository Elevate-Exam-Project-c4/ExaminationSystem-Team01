using exam_system.Domain.Common;

namespace exam_system.Persistence.DataAccess;

public interface IGenericRepository<T> where T : BaseEntity
{
    public Task<T?> GetByIdAsync(Guid id);
    public Task<IEnumerable<T>> GetAllAsync();
    public void Add(T entity);
    public void Update(T entity);
    public void Delete(T entity);
}
