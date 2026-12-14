using exam_system.Domain.Enums;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Questions.UpdateQuestions.Commands
{
    public record UpdateQuestionCommand(Guid Id, string Text, string Explanation , QuestionStatus Status) : IRequest<RequestResponse<Guid>>
    {
    }
}
