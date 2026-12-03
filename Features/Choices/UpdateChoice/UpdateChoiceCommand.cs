using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Choices.UpdateChoice
{
    public record UpdateChoiceCommand(Guid id,string text) : IRequest<RequestResponse>;

}
