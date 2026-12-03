using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Diplomas.EnrollDiploma.Commands
{
    public record CreateEnrollmentCommand(Guid StudentId, Guid DiplomaId): IRequest<RequestResponse<Guid>>
    {
    }
}
