using exam_system.Features.AttemptAnswers.GetAttemptAnswerById.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AttemptAnswers.GetAttemptAnswerById.Queries
{
    public record GetAttemptAnswerByIdQuery(Guid attemptId, Guid questionId) : IRequest<RequestResponse<AttemptAnswerDTO?>>
    {
    }
}
