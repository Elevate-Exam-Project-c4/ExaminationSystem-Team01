using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Diplomas.AdminDeleteDiploma.Commands
{
    public record DeleteDiplomaCommand(Guid DiplomaId) : IRequest<RequestResponse>
    {
    }
}
