using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AnswerQuestion.UpdateAttemptAnswer.Commands
{
    public record UpdateAttemptAnswerCommand(Guid attemptId, Guid questionId, Guid? selectedChoiceId) : IRequest<RequestResponse<bool>>
    {
    }
}
