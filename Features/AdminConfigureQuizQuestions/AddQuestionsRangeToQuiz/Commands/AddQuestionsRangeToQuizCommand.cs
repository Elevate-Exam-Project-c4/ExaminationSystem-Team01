using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.AddQuestionsRangeToQuiz.Commands
{
    public record AddQuestionsRangeToQuizCommand(Guid QuizId, Dictionary<Guid, int> QuestionOrders) : IRequest<RequestResponse<bool>>;
}
