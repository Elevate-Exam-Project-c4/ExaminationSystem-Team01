using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.DTOs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Handlers
{
    public class ReOrderQuizQuestionsCommandHandler : IRequestHandler<ReOrderQuizQuestionsCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
        private readonly IUnitOfWork _unitOfWork;
        public ReOrderQuizQuestionsCommandHandler(IGenericRepository<QuizQuestion> quizQuestionRepository, IUnitOfWork unitOfWork)
        {
            _quizQuestionRepository = quizQuestionRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<bool>> Handle(ReOrderQuizQuestionsCommand request, CancellationToken cancellationToken)
        {
            var quizQuestions = await _quizQuestionRepository.GetAll()
                .Where(qq => qq.QuizId == request.quizId)
                .ToListAsync(cancellationToken);

            //check if the questionIDs list is null
            if (request.questionIds == null)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.InvalidQuestions);
            }
            if (quizQuestions.Count == 0)
            {
                return RequestResponse<bool>.OK(true);
            }
            //Calculate temporary offset
            var offset = Math.Max(
                quizQuestions.Select(qq => qq.OrderIndex).DefaultIfEmpty(0).Max(),
                request.questionIds.Count
                ) + 1;

            //Assign temporary order indexes
            foreach (var question in quizQuestions)
            {
                question.OrderIndex = question.OrderIndex + offset;
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            //Create dictionary for final order indexes
            var finalOrders = request.questionIds
                .Select((questionId, index) => new
                {
                    QuestionId = questionId,
                    OrderIndex = index + 1
                })
                .ToDictionary(x => x.QuestionId, x => x.OrderIndex);

            //Assign final order indexes
            foreach (var question in quizQuestions)
            {
                question.OrderIndex = finalOrders[question.QuestionId];
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            return RequestResponse<bool>.OK(true);
        }
    }
}
