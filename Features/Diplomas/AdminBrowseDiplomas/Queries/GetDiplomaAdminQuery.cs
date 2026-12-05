using exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries
{
    public record GetDiplomaAdminQuery(int PageIndex = 1, int PageSize = 20): IRequest<RequestResponse<PaginatedResult<AdminBrowseDiplomaDto>>>
    {
    }
}
