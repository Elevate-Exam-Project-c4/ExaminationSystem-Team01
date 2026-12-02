using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOs;
using exam_system.Features.Diplomas.AdminGetDiplomaDetail.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminGetDiplomaDetail.Handlers
{
    public class GetDiplomaDetailAdminQueryHandler : IRequestHandler<GetDiplomaDetailAdminQuery, RequestResponse<AdminBrowseDiplomaDto>>
    {
        private readonly IGenericRepository<Diploma> _repository;

        public GetDiplomaDetailAdminQueryHandler(IGenericRepository<Diploma> repository)
        {
            _repository = repository;
        }

        public async Task<RequestResponse<AdminBrowseDiplomaDto>> Handle(GetDiplomaDetailAdminQuery request, CancellationToken cancellationToken)
        {
            var diploma = await _repository.GetAllAsNoTracking().Where(d => d.Id == request.Id)
            .Select(AdminBrowseDiplomaDto.projection)
            .FirstOrDefaultAsync(cancellationToken);

            return diploma is null
                ? RequestResponse<AdminBrowseDiplomaDto>.Fail(Error.NotFound("Diploma.NotFound", "No diploma with this id exists"))
                : RequestResponse<AdminBrowseDiplomaDto>.OK(diploma);
            

        }
    }
}
