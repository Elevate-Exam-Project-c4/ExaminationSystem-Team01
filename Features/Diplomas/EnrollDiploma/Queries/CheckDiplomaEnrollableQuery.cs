using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Diplomas.EnrollDiploma.Queries
{
    public record CheckDiplomaEnrollableQuery(Guid DiplomaId): IRequest<RequestResponse>
    {
    }
}
