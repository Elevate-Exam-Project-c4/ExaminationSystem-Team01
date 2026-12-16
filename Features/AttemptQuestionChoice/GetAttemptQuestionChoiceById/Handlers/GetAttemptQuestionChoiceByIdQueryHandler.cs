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
    public class GetAttemptQuestionChoiceByIdQueryHandler : IRequestHandler<GetAttemptQuestionChoiceByIdQuery, RequestResponse<bool>>
    {
        private readonly IGenericRepository<Domain.Entities.Examination_Assessment.AttemptQuestionChoice> _repository;
        public GetAttemptQuestionChoiceByIdQueryHandler(IGenericRepository<Domain.Entities.Examination_Assessment.AttemptQuestionChoice> repository)
        {
            _repository = repository;
        }

        public async Task<RequestResponse<bool>> Handle(GetAttemptQuestionChoiceByIdQuery request, CancellationToken cancellationToken)
        {
            var attemptQuestionChoice = await _repository.GetAll()
                .AnyAsync(aq => aq.AttemptId == request.attemptId && aq.QuestionId == request.questionId && aq.ChoiceId == request.ChoiceId , cancellationToken);

            if (!attemptQuestionChoice)
            {
                return RequestResponse<bool>.Fail(QuestionErrors.NotFound(request.questionId));
            }
            return RequestResponse<bool>.OK(true);
        }
    }
}
