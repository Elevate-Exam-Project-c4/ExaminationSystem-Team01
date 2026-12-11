using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.DTOs;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
namespace exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Handlers
{
    public class GetReOrderQuizQuestionsQueryHandler : IRequestHandler<GetReOrderQuizQuestionsQuery, RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>>
    {
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
        public GetReOrderQuizQuestionsQueryHandler(IGenericRepository<QuizQuestion> quizQuestionRepository)
        {
            _quizQuestionRepository = quizQuestionRepository;
        }
        public async Task<RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>> Handle(GetReOrderQuizQuestionsQuery request, CancellationToken cancellationToken)
        {
            if(request.QuizId == Guid.Empty)
            {
                return RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>.Fail(QuizQuestionErrors.InvalidQuizId);
            }

            var pagedResult = await _quizQuestionRepository.GetAllAsNoTracking()
                .Where(qq => qq.QuizId == request.QuizId)
                .OrderBy(qq => qq.OrderIndex)
                .Select(qq => new ReOrderedQuizQuestionDTO
                {
                    QuizId = qq.QuizId,
                    QuestionId = qq.QuestionId,
                    OrderIndex = qq.OrderIndex
                })
                .ToPagedResultAsync(request.paginationRequest, cancellationToken);
            return RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>.OK(pagedResult);
        }
    
    }
}
