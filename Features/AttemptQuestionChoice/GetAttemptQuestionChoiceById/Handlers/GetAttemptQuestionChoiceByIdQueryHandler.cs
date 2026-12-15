using exam_system.Features.AttemptQuestion.GetAttemptQuestionById.DTOs;
using exam_system.Features.AttemptQuestionChoice.GetAttemptQuestionChoiceById.DTOs;
using exam_system.Features.AttemptQuestionChoice.GetAttemptQuestionChoiceById.Queries;
using exam_system.Features.Questions;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.AttemptQuestionChoice.GetAttemptQuestionChoiceById.Handlers
{
    public class GetAttemptQuestionChoiceByIdQueryHandler : IRequestHandler<GetAttemptQuestionChoiceByIdQuery, RequestResponse<AttemptQuestionChoiceDTO>>
    {
        private readonly IGenericRepository<Domain.Entities.Examination_Assessment.AttemptQuestionChoice> _repository;
        public GetAttemptQuestionChoiceByIdQueryHandler(IGenericRepository<Domain.Entities.Examination_Assessment.AttemptQuestionChoice> repository)
        {
            _repository = repository;
        }

        public async Task<RequestResponse<AttemptQuestionChoiceDTO>> Handle(GetAttemptQuestionChoiceByIdQuery request, CancellationToken cancellationToken)
        {
            var attemptQuestionChoice = await _repository.GetAll()
                .Where(aq => aq.AttemptId == request.attemptId && aq.QuestionId == request.questionId && aq.ChoiceId == request.ChoiceId)
                .FirstOrDefaultAsync(cancellationToken);

            if (attemptQuestionChoice is null)
            {
                return RequestResponse<AttemptQuestionChoiceDTO>.Fail(QuestionErrors.NotFound(request.questionId));
            }
            var DTO = new AttemptQuestionChoiceDTO
            {
                QuestionId = attemptQuestionChoice.QuestionId,
                AttemptId = attemptQuestionChoice.AttemptId,
                ChoiceId = attemptQuestionChoice.ChoiceId
            };

            return RequestResponse<AttemptQuestionChoiceDTO>.OK(DTO);
        }
    }
}
