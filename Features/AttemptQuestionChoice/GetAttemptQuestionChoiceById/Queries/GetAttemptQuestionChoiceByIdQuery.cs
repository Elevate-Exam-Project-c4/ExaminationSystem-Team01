using exam_system.Features.AttemptQuestion.GetAttemptQuestionById.DTOs;
using exam_system.Features.AttemptQuestionChoice.GetAttemptQuestionChoiceById.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AttemptQuestionChoice.GetAttemptQuestionChoiceById.Queries
{
    public record GetAttemptQuestionChoiceByIdQuery(Guid attemptId, Guid questionId , Guid ChoiceId) : IRequest<RequestResponse<AttemptQuestionChoiceDTO>>
    {
    }
}
