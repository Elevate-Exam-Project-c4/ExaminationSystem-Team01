
using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.AddQuestionsRangeToQuiz.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.AddQuestionToQuiz.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.AdminConfigureQuizQuestions.AddQuestionsToQuiz.Handlers
{
    public class AddQuestionsRangeToQuizCommandHandler
        : IRequestHandler<AddQuestionsRangeToQuizCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AddQuestionsRangeToQuizCommandHandler(
            IGenericRepository<QuizQuestion> quizQuestionRepository,
            IUnitOfWork unitOfWork)
        {
            _quizQuestionRepository = quizQuestionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse<bool>> Handle(
            AddQuestionsRangeToQuizCommand request,
            CancellationToken cancellationToken)
        {
            // Get existing questions in the quiz
            var quizQuestions = _quizQuestionRepository.GetAll()
                .Where(q => q.QuizId == request.QuizId);

            var existingQuestionIds = await quizQuestions
                .Select(q => q.QuestionId)
                .ToListAsync(cancellationToken);

            if (request.QuestionOrders.Keys.Any(existingQuestionIds.Contains))
            {
                return RequestResponse<bool>.Fail(
                    QuizQuestionErrors.InvalidQuestions);
            }

            var requestedOrders = request.QuestionOrders.Values.ToList();
            if (requestedOrders.Any(order => order <= 0) || requestedOrders.Distinct().Count() != requestedOrders.Count)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.InvalidQuestionOrder);
            }
            var taken = await quizQuestions.AnyAsync(q => requestedOrders.Contains(q.OrderIndex), cancellationToken);
            if (taken)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.InvalidQuestionOrder);
            }
            var newQuizQuestions = request.QuestionOrders.Keys
                .Select(q =>
                {
                    return new QuizQuestion
                    {
                        QuizId = request.QuizId,
                        QuestionId = q,
                        OrderIndex = request.QuestionOrders[q]
                    };
                })
                .ToList();

            // Add all questions at once
            _quizQuestionRepository.AddRange(newQuizQuestions);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse<bool>.OK(true);
        }
    }
}
