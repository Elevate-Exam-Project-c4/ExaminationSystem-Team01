using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Questions.GetAllQuestions.GetAllQuestionsDTOs;
using exam_system.Features.Questions.GetAllQuestions.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Questions.GetAllQuestions.Handlers
{
    public class GetAllQuestionsQueryHandler : IRequestHandler<GetAllQuestionsQuery, RequestResponse<PaginatedResult<GetAllQuestionsDTO>>>
    {
        private readonly IGenericRepository<Question> _questionRepository;
        public GetAllQuestionsQueryHandler(IGenericRepository<Question> questionRepository)
        {
            _questionRepository = questionRepository;
        }
        public async Task<RequestResponse<PaginatedResult<GetAllQuestionsDTO>>> Handle(GetAllQuestionsQuery request, CancellationToken cancellationToken)
        {
            var PaginationResult = await _questionRepository.GetAllAsNoTracking()
                .Select(q => new GetAllQuestionsDTO
                {
                    Context = q.Text,
                    Explain = q.Explanation ?? string.Empty,
                    Status = q.Status
                })
                .ToPagedResultAsync(request.Pagination, cancellationToken);
            return RequestResponse<PaginatedResult<GetAllQuestionsDTO>>.OK(PaginationResult);
        }
    }
}
