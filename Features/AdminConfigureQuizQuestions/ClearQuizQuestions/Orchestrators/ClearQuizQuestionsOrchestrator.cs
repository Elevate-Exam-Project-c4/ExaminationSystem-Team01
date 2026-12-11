using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.ClearQuizQuestions.Orchestrators
{
    public record ClearQuizQuestionsOrchestrator(Guid quizId) : IRequest<RequestResponse<bool>>
    {
    }
}
