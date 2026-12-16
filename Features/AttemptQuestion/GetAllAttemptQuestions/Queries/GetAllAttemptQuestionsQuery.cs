using exam_system.Features.AttemptQuestion.GetAllAttemptQuestions.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AttemptQuestion.GetAllAttemptQuestions.Queries
{
    public record GetAllAttemptQuestionsQuery(Guid attemptId) : IRequest<RequestResponse<List<GetAllAttemptQuestionsDTO>>>
    {
    }
}
