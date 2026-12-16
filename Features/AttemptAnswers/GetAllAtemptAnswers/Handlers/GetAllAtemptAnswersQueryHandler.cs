using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Features.AnswerQuestion.Errors;
using exam_system.Features.AttemptAnswers.GetAllAtemptAnswers.DTOs;
using exam_system.Features.AttemptAnswers.GetAllAtemptAnswers.Queries;
using exam_system.Features.AttemptQuestion.GetAllAttemptQuestions.DTOs;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace exam_system.Features.AttemptAnswers.GetAllAtemptAnswers.Handlers
{
    public class GetAllAtemptAnswersQueryHandler : IRequestHandler<GetAllAtemptAnswersQuery, RequestResponse<List<GetAllAtemptAnswersDTO>>>
    {
        private readonly IGenericRepository<AttemptAnswer> _repository;
        public GetAllAtemptAnswersQueryHandler(IGenericRepository<AttemptAnswer> repository)
        {
            _repository = repository;
        }
        public async Task<RequestResponse<List<GetAllAtemptAnswersDTO>>> Handle(GetAllAtemptAnswersQuery request, CancellationToken cancellationToken)
        {
            if (request.attemptId == Guid.Empty)
                return RequestResponse<List<GetAllAtemptAnswersDTO>>.Fail(AnswerQuestionErrors.InvalidAttemptId);

            var attemptAnswers = await _repository.GetAll()
                .Where(aq => aq.AttemptId == request.attemptId &&
                             aq.SelectedChoiceId.HasValue &&
                             aq.SelectedChoiceId.Value != Guid.Empty)
                .Select(aq => new GetAllAtemptAnswersDTO
                {
                    AttemptId = aq.AttemptId,
                    QuestionId = aq.QuestionId,
                    SelectedChoiceId = aq.SelectedChoiceId
                })
                .ToListAsync(cancellationToken);

            return RequestResponse<List<GetAllAtemptAnswersDTO>>.OK(attemptAnswers);
        }
    }
}
