using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Questions.UpdateQuestions.Orchestrators
{
    public record UpdateQuestionOrchestrator(Guid Id, string Text, string Explanation) : IRequest<RequestResponse<Guid>>
    {
    }
}
