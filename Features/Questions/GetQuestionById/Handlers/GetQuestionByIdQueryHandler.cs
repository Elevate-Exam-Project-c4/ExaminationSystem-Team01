using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Questions.GetQuestionById.DTOs;
using exam_system.Features.Questions.GetQuestionById.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace exam_system.Features.Questions.GetQuestionById.Handlers
{
    public class GetQuestionByIdQueryHandler : IRequestHandler<GetQuestionByIdQuery, RequestResponse<GetQuestionByIdDTO>>
    {
        private readonly IGenericRepository<Question> _questionRepository;
        public GetQuestionByIdQueryHandler(IGenericRepository<Question> questionRepository)
        {
            _questionRepository = questionRepository;
        }
        public async Task<RequestResponse<GetQuestionByIdDTO>> Handle(GetQuestionByIdQuery request, CancellationToken cancellationToken)
        {
            var question = await _questionRepository.GetAll()
                .Where(q => q.Id == request.Id)
                .Select(q => new GetQuestionByIdDTO
                {
                    Context = q.Text,
                    Explain = q.Explanation ?? string.Empty,
                    Status = q.Status
                })
                .FirstOrDefaultAsync(cancellationToken);
            if(question is null)
            {
                return RequestResponse<GetQuestionByIdDTO>.Fail(QuestionErrors.NotFound(request.Id));
            }
            return RequestResponse<GetQuestionByIdDTO>.OK(question);
        }
    }
}
