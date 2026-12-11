using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.ConfigureQuizQuestions.Orchestrators
{
    public record ConfigureQuizQuestionsCommandOrchestrator(Guid quizId, List<Guid> questionIds) : IRequest<RequestResponse<bool>>;
}
