using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Domain.Interfaces.QuestionInterfaces;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence.Implementation.QuestionImplementation
{
    public class QuestionRepository : GenericRepository<Question>, IQuestionRepository
    {
        public QuestionRepository(AppDbContext _context): base(_context)
        {
            
        }
        public async Task<bool> IsQuestionLocked(Guid id)
        {
            return await GetAll()
                .Where(q => q.Id == id)
                .AnyAsync(q => q.QuizQuestions.Any(qq => qq.Quiz.Status == QuizStatus.Published || qq.Quiz.Attempts.Any()));
        }
    }
}
