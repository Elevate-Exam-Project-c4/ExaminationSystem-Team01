namespace exam_system.Persistence.DataAccess;

public interface IUnitOfWork : IDisposable
{
    Task<int> SaveChangesAsync();
}
