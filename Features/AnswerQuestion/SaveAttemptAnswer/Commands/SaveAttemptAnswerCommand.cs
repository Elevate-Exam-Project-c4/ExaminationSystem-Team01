using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AnswerQuestion.SaveAttemptAnswer.Commands
{
    public record SaveAttemptAnswerCommand(Guid attemptId , Guid questionId , Guid? selectedChoiceId) : IRequest<RequestResponse<bool>>
    {
    }
}
