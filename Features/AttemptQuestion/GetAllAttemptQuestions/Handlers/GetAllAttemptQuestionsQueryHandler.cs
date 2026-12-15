using exam_system.Features.AnswerQuestion.Errors;
using exam_system.Features.AttemptQuestion.GetAllAttemptQuestions.DTOs;
using exam_system.Features.AttemptQuestion.GetAllAttemptQuestions.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.AttemptQuestion.GetAllAttemptQuestions.Handlers
{
    public class GetAllAttemptQuestionsQueryHandler : IRequestHandler<GetAllAttemptQuestionsQuery, RequestResponse<List<GetAllAttemptQuestionsDTO>>>
    {
        private readonly IGenericRepository<Domain.Entities.Examination_Assessment.AttemptQuestion> _repository;
        public GetAllAttemptQuestionsQueryHandler(IGenericRepository<Domain.Entities.Examination_Assessment.AttemptQuestion> repository)
        {
            _repository = repository;
        }
        public async Task<RequestResponse<List<GetAllAttemptQuestionsDTO>>> Handle(GetAllAttemptQuestionsQuery request, CancellationToken cancellationToken)
        {
            if (request.attemptId == Guid.Empty)
                return RequestResponse<List<GetAllAttemptQuestionsDTO>>.Fail(AnswerQuestionErrors.InvalidAttemptId);

            var attemptQuestions = await _repository.GetAll()
                .Where(aq => aq.AttemptId == request.attemptId)
                .OrderBy(aq => aq.OrderIndex)
                .Select(aq => new GetAllAttemptQuestionsDTO
                {
                    AttemptId = aq.AttemptId,
                    QuestionId = aq.QuestionId,
                    OrderIndex = aq.OrderIndex
                })
                .ToListAsync(cancellationToken);

            return RequestResponse<List<GetAllAttemptQuestionsDTO>>.OK(attemptQuestions);
        }
    }
}
