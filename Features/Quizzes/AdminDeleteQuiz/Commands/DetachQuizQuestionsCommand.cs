using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Commands
{
    public record DetachQuizQuestionsCommand(Guid QuizId) : IRequest<RequestResponse>;
}
