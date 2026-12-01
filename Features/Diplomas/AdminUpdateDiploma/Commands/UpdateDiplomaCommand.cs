using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Commands
{
    public record UpdateDiplomaCommand(Guid DiplomaId, string Title, string? Description) : IRequest<RequestResponse>
    {
    }
}
