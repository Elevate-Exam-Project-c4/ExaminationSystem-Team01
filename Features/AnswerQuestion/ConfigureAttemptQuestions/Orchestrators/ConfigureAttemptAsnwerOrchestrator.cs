using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AnswerQuestion.ConfigureAttemptQuestions.Orchestrators
{
    public record ConfigureAttemptAsnwerOrchestrator(Guid attemptId , Guid questionId , Guid? selectedChoiceId) : IRequest<RequestResponse<bool>>
    {
    }
}
