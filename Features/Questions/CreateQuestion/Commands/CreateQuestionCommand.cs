using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Questions.CreateQuestion.Commands
{
    public record CreateQuestionCommand(string text , string explaination = "") : IRequest<RequestResponse<Guid?>>
    {
    }
}
