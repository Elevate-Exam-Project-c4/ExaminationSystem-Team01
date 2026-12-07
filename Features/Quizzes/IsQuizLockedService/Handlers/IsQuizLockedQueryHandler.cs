using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.Quizzes.IsQuizLockedService.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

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
            var quiz = _quizRepository.GetAll()
                .Where(q => q.Id == request.QuizId)
                .Select(q => new
                {
                    status = q.Status,
                    hasAttempts = q.Attempts.Any()
                }).FirstOrDefault();
            if(quiz == null)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizNotFound);
            }
            if(quiz.status == QuizStatus.Published || quiz.hasAttempts)
            {
                return RequestResponse<bool>.OK(true);
            }
            return RequestResponse<bool>.OK(false);
        }
    }
}
