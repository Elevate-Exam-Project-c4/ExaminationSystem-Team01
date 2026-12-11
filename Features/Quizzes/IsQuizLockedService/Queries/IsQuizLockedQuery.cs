using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.IsQuizLockedService.Queries
{
    public record IsQuizLockedQuery(Guid QuizId) : IRequest<RequestResponse<bool>>
    {
    }
}
