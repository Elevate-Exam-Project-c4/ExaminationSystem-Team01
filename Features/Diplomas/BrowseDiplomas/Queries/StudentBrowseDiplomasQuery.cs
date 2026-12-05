using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Queries
{
    public record StudentBrowseDiplomasQuery(int PageIndex, int PageSize): IRequest<RequestResponse<PaginatedResult<StudentBrowseDiplomasDto>>>
    {
    }
}
