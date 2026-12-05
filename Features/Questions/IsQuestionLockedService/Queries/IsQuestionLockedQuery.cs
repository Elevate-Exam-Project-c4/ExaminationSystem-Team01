using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Questions.IsQuestionLockedService.Queries
{
    public record IsQuestionLockedQuery(Guid questionId) : IRequest<RequestResponse<bool>>
    {
    }
}
