using exam_system.Features.AttemptQuestion.GetAttemptQuestionById.DTOs;
using exam_system.Features.AttemptQuestion.GetAttemptQuestionById.Queries;
using exam_system.Features.Questions;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.AttemptQuestion.GetAttemptQuestionById.Handlers
{
    public class GetAttemptQuestionByIdQueryHandler : IRequestHandler<GetAttemptQuestionByIdQuery, RequestResponse<AttemptQuestionDTO>>
    {
        private readonly IGenericRepository<Domain.Entities.Examination_Assessment.AttemptQuestion> _repository;
        public GetAttemptQuestionByIdQueryHandler(IGenericRepository<Domain.Entities.Examination_Assessment.AttemptQuestion> repository)
        {
            _repository = repository;
        }
        public async Task<RequestResponse<AttemptQuestionDTO>> Handle(GetAttemptQuestionByIdQuery request, CancellationToken cancellationToken)
        {
            var attemptQuestion = await _repository.GetAll()
                .Where(aq => aq.AttemptId == request.attemptId && aq.QuestionId == request.questionId)
                .Select(aq => new AttemptQuestionDTO
                {
                    QuestionId = aq.QuestionId,
                    AttemptId =  aq.AttemptId,
                    OrderIndex = aq.OrderIndex
                })
                .FirstOrDefaultAsync(cancellationToken);

            if(attemptQuestion is null)
            {
                return RequestResponse<AttemptQuestionDTO>.Fail(QuestionErrors.NotFound(request.questionId));
            }
            return RequestResponse<AttemptQuestionDTO>.OK(attemptQuestion);
        }
    }
}
