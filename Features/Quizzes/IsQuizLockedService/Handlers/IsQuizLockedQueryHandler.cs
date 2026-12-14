using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.Quizzes.IsQuizLockedService.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.IsQuizLockedService.Handlers
{
    public class IsQuizLockedQueryHandler : IRequestHandler<IsQuizLockedQuery, RequestResponse<bool>>
    {
        private readonly IGenericRepository<Quiz> _quizRepository;
        public IsQuizLockedQueryHandler(IGenericRepository<Quiz> quizRepository)
        {
            _quizRepository = quizRepository;
        }
        public async Task<RequestResponse<bool>> Handle(IsQuizLockedQuery request, CancellationToken cancellationToken)
        {
            var quiz = await _quizRepository.GetAll()
                .IgnoreQueryFilters()
                .Where(q => q.Id == request.QuizId && q.IsDeleted == false)
                .Select(q => new
                {
                    status = q.Status,
                    hasAttempts = q.Attempts.Any()
                }).FirstOrDefaultAsync();

            if(quiz == null)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizNotFound);
            }
            return RequestResponse<bool>.OK(quiz.status != QuizStatus.Draft || quiz.hasAttempts);
        }
    }
}
