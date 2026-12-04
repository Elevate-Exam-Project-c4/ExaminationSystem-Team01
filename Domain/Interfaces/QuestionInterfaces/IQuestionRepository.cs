using exam_system.Domain.Entities.ContentManagement;
using exam_system.Persistence.DataAccess;

namespace exam_system.Domain.Interfaces.QuestionInterfaces
{
    public interface IQuestionRepository : IGenericRepository<Question>
    {
        public Task<bool> IsQuestionLocked(Guid id);
    }
}
