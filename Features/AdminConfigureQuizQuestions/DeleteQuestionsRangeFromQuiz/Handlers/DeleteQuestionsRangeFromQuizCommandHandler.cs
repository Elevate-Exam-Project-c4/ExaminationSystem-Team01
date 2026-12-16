using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionsRangeFromQuiz.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionsRangeFromQuiz.Handlers
{
    public class DeleteQuestionsRangeFromQuizCommandHandler : IRequestHandler<DeleteQuestionsRangeFromQuizCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteQuestionsRangeFromQuizCommandHandler(
            IGenericRepository<QuizQuestion> quizQuestionRepository,
            IUnitOfWork unitOfWork)
        {
            _quizQuestionRepository = quizQuestionRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<bool>> Handle(DeleteQuestionsRangeFromQuizCommand request, CancellationToken cancellationToken)
        {
            if (request.questionIds == null ||
                request.questionIds.Count == 0 ||
                request.questionIds.Any(id => id == Guid.Empty) ||
                request.questionIds.Distinct().Count() != request.questionIds.Count)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.InvalidQuestions);
            }
            var quizQuestions = await _quizQuestionRepository.GetAll()
                .Where(q => q.QuizId == request.quizId && request.questionIds.Contains(q.QuestionId))
                .ToListAsync(cancellationToken);
            if (quizQuestions.Count != request.questionIds.Count)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.InvalidQuestions);
            }
            _quizQuestionRepository.DeleteRange(quizQuestions);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<bool>.OK(true);
        }
    }
}
