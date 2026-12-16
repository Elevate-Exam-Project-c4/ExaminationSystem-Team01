using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Features.AttemptAnswers.GetAttemptAnswerById.DTOs;
using exam_system.Features.AttemptAnswers.GetAttemptAnswerById.Queries;
using exam_system.Features.Questions;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.AttemptAnswers.GetAttemptAnswerById.Handlers
{
    public class GetAttemptAnswerByIdQueryHandler : IRequestHandler<GetAttemptAnswerByIdQuery, RequestResponse<AttemptAnswerDTO?>>
    {
        private readonly IGenericRepository<AttemptAnswer> _repository;
        public GetAttemptAnswerByIdQueryHandler(IGenericRepository<Domain.Entities.Examination_Assessment.AttemptAnswer> repository)
        {
            _repository = repository;
        }

        public async Task<RequestResponse<AttemptAnswerDTO?>> Handle(GetAttemptAnswerByIdQuery request, CancellationToken cancellationToken)
        {
            var attemptAnswer = await _repository.GetAll()
                .Where(aq => aq.AttemptId == request.attemptId && aq.QuestionId == request.questionId)
                .Select(aa => new AttemptAnswerDTO
                {
                    AttemptId = aa.AttemptId,
                    QuestionId = aa.QuestionId
                })
                .FirstOrDefaultAsync(cancellationToken);


            if (attemptAnswer is null)
            {
                return RequestResponse<AttemptAnswerDTO?>.OK(null);
            }
            return RequestResponse<AttemptAnswerDTO?>.OK(attemptAnswer);
        }
    }
}
