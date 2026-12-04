using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Questions.DeleteQuestion.Orchestrators
{
    public record DeleteQuestionOrchestrator(Guid Id) : IRequest<RequestResponse<bool>>
    {
    }
}
