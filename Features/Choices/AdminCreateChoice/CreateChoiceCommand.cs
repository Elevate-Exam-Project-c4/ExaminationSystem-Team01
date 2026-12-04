using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Choices.AdminCreateChoice
{
    public record CreateChoiceCommand(string text) : IRequest<RequestResponse<Guid>>;
}
