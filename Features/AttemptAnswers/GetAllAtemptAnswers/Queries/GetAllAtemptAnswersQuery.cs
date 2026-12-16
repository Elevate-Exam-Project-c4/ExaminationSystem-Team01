using exam_system.Features.AttemptAnswers.GetAllAtemptAnswers.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AttemptAnswers.GetAllAtemptAnswers.Queries
{
    public record GetAllAtemptAnswersQuery(Guid attemptId) : IRequest<RequestResponse<List<GetAllAtemptAnswersDTO>>>
    {
    }
}
