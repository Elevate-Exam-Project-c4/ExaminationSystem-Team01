using exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Diplomas.AdminGetDiplomaDetail.Queries
{
    public record GetDiplomaDetailAdminQuery(Guid Id): IRequest<RequestResponse<AdminBrowseDiplomaDto>>
    {
    }
}
