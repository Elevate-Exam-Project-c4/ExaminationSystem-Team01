using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionsRangeFromQuiz.Commands
{
    public record DeleteQuestionsRangeFromQuizCommand(Guid quizId , List<Guid> questionIds) : IRequest<RequestResponse<bool>>
    {
    }
}
