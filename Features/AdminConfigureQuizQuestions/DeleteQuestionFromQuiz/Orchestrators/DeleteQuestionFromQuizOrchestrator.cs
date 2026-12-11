using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionFromQuiz.Orchestrators
{
    public record DeleteQuestionFromQuizOrchestrator(Guid QuestionId, Guid QuizId) : IRequest<RequestResponse<bool>>
    {
    }
}
