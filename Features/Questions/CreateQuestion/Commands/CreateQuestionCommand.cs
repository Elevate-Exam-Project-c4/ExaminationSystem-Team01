using exam_system.Domain.Enums;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Questions.CreateQuestion.Commands
{
    public record CreateQuestionCommand(string text , string explaination = "", QuestionStatus status = QuestionStatus.Draft) : IRequest<RequestResponse<Guid?>>
    {
    }
}
