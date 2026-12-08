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
        //private readonly IGenericRepository<QuizAttempt> _quizAttemptrepo;
        public IsQuestionLockedQueryHandler(IGenericRepository<QuizQuestion> quizQuestionrepo)
        {
            _quizQuestionrepo = quizQuestionrepo;
            //_quizAttemptrepo = quizAttemptrepo;
        }
        public async Task<RequestResponse<bool>> Handle(IsQuestionLockedQuery request, CancellationToken cancellationToken)
        {
            //IQueryable<QuizAttempt> attempts = _quizAttemptrepo.GetAll()
            //    .IgnoreQueryFilters();

            //var isQuestionLocked = _quizQuestionrepo.GetAll()
            //    .Where(qq => qq.QuestionId == request.questionId)
            //    .Any(qq => qq.Quiz.Status == QuizStatus.Published
            //        || attempts.Any(t => t.QuizId == qq.QuizId));

            //return RequestResponse<bool>.OK(isQuestionLocked);
            var isQuestionLocked = _quizQuestionrepo.GetAll()
            .IgnoreQueryFilters()
            .Where(qq => qq.QuestionId == request.questionId
              && !qq.IsDeleted
              && !qq.Quiz.IsDeleted)
            .Any(qq => qq.Quiz.Status == QuizStatus.Published
                || qq.Quiz.Attempts.Any());

            return RequestResponse<bool>.OK(isQuestionLocked);
        }
    }
}
