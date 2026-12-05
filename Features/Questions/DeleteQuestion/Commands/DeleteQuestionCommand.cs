using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Questions.DeleteQuestion.Commands
{
    public record DeleteQuestionCommand(Guid Id) : IRequest<RequestResponse<bool>>
    {
    }
}
