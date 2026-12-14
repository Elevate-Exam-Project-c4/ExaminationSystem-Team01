using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.AddQuestionToQuiz.Commands
{
    public record AddQuestionToQuizCommand(Guid QuestionId ,Guid QuizId , int QuestionOrder = 0) : IRequest<RequestResponse<bool>>
    {
    }
}
