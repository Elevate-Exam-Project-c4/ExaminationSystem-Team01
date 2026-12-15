using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.UpdateQuestionOrderIndex.Command
{
    public record UpdateQuestionOrderIndexAfterOffsetCommand(Guid quizId , Guid questionId , int orderIndex) : IRequest<RequestResponse<bool>>
    {
    }
}
