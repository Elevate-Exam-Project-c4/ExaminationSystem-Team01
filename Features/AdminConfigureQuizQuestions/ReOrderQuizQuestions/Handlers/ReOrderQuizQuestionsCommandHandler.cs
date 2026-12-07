using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.DTOs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Handlers
{
    public class ReOrderQuizQuestionsCommandHandler : IRequestHandler<ReOrderQuizQuestionsCommand, RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>>
    {
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
        private readonly IUnitOfWork _unitOfWork;
        public ReOrderQuizQuestionsCommandHandler(IGenericRepository<QuizQuestion> quizQuestionRepository, IUnitOfWork unitOfWork)
        {
            _quizQuestionRepository = quizQuestionRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>> Handle(ReOrderQuizQuestionsCommand request, CancellationToken cancellationToken)
        {
            var quizQuestions = _quizQuestionRepository.GetAll()
                .Where(qq => qq.QuizId == request.quizId)
                .ToList();

            //Calculate temporary offset
            var offset = Math.Max(quizQuestions.Max(qq => qq.OrderIndex), request.questionIds.Count) + 1;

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

            var finalOrderedQuestions = quizQuestions
                .OrderBy(qq => qq.OrderIndex)
                .Select(qq => new ReOrderedQuizQuestionDTO
                {
                    QuizId = qq.QuizId,
                    QuestionId = qq.QuestionId,
                    OrderIndex = qq.OrderIndex
                })
                .AsQueryable();

            var paginatedResult = await finalOrderedQuestions
                .ToPagedResultAsync(request.paginationRequest, cancellationToken);
            return RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>.OK(paginatedResult);
        }
    }
}
