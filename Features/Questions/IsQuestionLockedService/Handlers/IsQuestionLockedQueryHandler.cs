using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Questions.IsQuestionLockedService.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Questions.IsQuestionLockedService.Handlers
{
    public class IsQuestionLockedQueryHandler : IRequestHandler<IsQuestionLockedQuery , RequestResponse<bool>>
    {
        private readonly IGenericRepository<QuizQuestion> _quizQuestionrepo;
        public IsQuestionLockedQueryHandler(IGenericRepository<QuizQuestion> quizQuestionrepo)
        {
            _quizQuestionrepo = quizQuestionrepo;
        }
        public async Task<RequestResponse<bool>> Handle(IsQuestionLockedQuery request, CancellationToken cancellationToken)
        {
            var isQuestionLocked = await _quizQuestionrepo.GetAll()
            .IgnoreQueryFilters()
            .Where(qq => qq.QuestionId == request.questionId
              && !qq.IsDeleted
              && !qq.Quiz.IsDeleted)
            .AnyAsync(qq => qq.Quiz.Status == QuizStatus.Published
                || qq.Quiz.Attempts.Any(), cancellationToken);

            return RequestResponse<bool>.OK(isQuestionLocked);
        }
    }
}
