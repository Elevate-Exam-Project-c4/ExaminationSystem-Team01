using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionFromQuiz.Commands
{
    public record DeleteQuestionFromQuizCommand(Guid QuestionId, Guid QuizId) : IRequest<RequestResponse<bool>>
    {
    }
}
