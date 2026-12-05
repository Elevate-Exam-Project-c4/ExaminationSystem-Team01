using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOs;
using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Handlers
{
    public class GetDiplomaAdminQueryHandler : IRequestHandler<GetDiplomaAdminQuery, RequestResponse<PaginatedResult<AdminBrowseDiplomaDto>>>
    {
        private readonly IGenericRepository<Diploma> _repository;

        public GetDiplomaAdminQueryHandler(IGenericRepository<Diploma> repository)
        {
            _repository = repository;
        }

        public async Task<RequestResponse<PaginatedResult<AdminBrowseDiplomaDto>>> Handle(GetDiplomaAdminQuery request, CancellationToken cancellationToken)
        {
            var result = _repository.GetAllAsNoTracking();

            var total = await result.CountAsync(cancellationToken);

            var offset = checked((int)(((long)request.PageIndex - 1) * request.PageSize));

            var items = await result
                .OrderBy(d => d.Title).ThenBy(d => d.Id)
                .Skip(offset)
                .Take(request.PageSize)
                .Select(d => new AdminBrowseDiplomaDto
                {
                    Id = d.Id,
                    Title = d.Title,
                    Description = d.Description,
                    QuizCount = d.Quizzes.Count(q => !q.IsDeleted),
                    EnrollmentCount = d.Enrollments.Count(e => !e.IsDeleted)
                })
                .ToListAsync(cancellationToken);


            var paginatedResult = new PaginatedResult<AdminBrowseDiplomaDto>
            {
                Items = items,
                TotalCount = total,
                PageNumber = request.PageIndex,
                PageSize = request.PageSize
            };

            return RequestResponse<PaginatedResult<AdminBrowseDiplomaDto>>.OK(
                paginatedResult
            );
        }
    }
}
