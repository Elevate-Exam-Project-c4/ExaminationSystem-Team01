using exam_system.Features.AttemptAnswers.GetAttemptAnswerById.DTOs;
using exam_system.Features.AttemptAnswers.GetAttemptAnswerById.Queries;
using exam_system.Features.Questions;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.AttemptAnswers.GetAttemptAnswerById.Handlers
{
    public class GetAttemptAnswerByIdQueryHandler : IRequestHandler<GetAttemptAnswerByIdQuery, RequestResponse<AttemptAnswerDTO>>
    {
        private readonly IGenericRepository<Domain.Entities.Examination_Assessment.AttemptAnswer> _repository;
        public GetAttemptAnswerByIdQueryHandler(IGenericRepository<Domain.Entities.Examination_Assessment.AttemptAnswer> repository)
        {
            _repository = repository;
        }

        public async Task<RequestResponse<AttemptAnswerDTO>> Handle(GetAttemptAnswerByIdQuery request, CancellationToken cancellationToken)
        {
            var attemptQuestion = await _repository.GetAll()
                .Where(aq => aq.AttemptId == request.attemptId && aq.QuestionId == request.questionId)
                .FirstOrDefaultAsync(cancellationToken);


            if (attemptQuestion is null)
            {
                var failDTO = new AttemptAnswerDTO()
                {
                    QuestionId = Guid.Empty,
                    AttemptId = Guid.Empty
                };
                return RequestResponse<AttemptAnswerDTO>.Fail(QuestionErrors.NotFound(request.questionId));
            }
            var successDTO = new AttemptAnswerDTO()
            {
                QuestionId = attemptQuestion.QuestionId,
                AttemptId = attemptQuestion.AttemptId
            };

            return RequestResponse<AttemptAnswerDTO>.OK(successDTO);
        }
    }
}
