using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Choices.GetChoiceById
{
    public record GetChoiceByIdQuery(Guid Id) : IRequest<RequestResponse<ChoiceByIdDto>>;

}
