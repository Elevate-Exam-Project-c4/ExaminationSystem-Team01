using exam_system.Features.AttemptQuestion.GetAttemptQuestionById.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AttemptQuestion.GetAttemptQuestionById.Queries
{
    public record GetAttemptQuestionByIdQuery(Guid attemptId , Guid questionId) : IRequest<RequestResponse<AttemptQuestionDTO>>
    {
    }
}
