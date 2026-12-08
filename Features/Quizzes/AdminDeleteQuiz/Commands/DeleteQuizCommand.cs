using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Commands
{
    public record DeleteQuizCommand(Guid QuizId) : IRequest<RequestResponse>;

}
