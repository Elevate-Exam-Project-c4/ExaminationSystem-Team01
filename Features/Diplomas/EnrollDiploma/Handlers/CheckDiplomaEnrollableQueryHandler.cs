using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Diplomas.EnrollDiploma.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.EnrollDiploma.Handlers
{
    public class CheckDiplomaEnrollableQueryHandler : IRequestHandler<CheckDiplomaEnrollableQuery, RequestResponse>
    {
        private readonly IGenericRepository<Diploma> _repository;

        public CheckDiplomaEnrollableQueryHandler(IGenericRepository<Diploma> repository)
        {
            _repository = repository;
        }

        public async Task<RequestResponse> Handle(CheckDiplomaEnrollableQuery request, CancellationToken cancellationToken)
        {
            // The diploma has no status of its own: it is visible when it is not deleted AND has at least
            // one published, non-deleted quiz. Missing, deleted and "no published quiz" all look the same (404).
            var enrollable = await _repository.GetAllAsNoTracking()
                .AnyAsync(d => d.Id == request.DiplomaId
                            && !d.IsDeleted
                            && d.Quizzes.Any(q => q.Status == QuizStatus.Published && !q.IsDeleted),
                          cancellationToken);

            return enrollable
                ? RequestResponse.OK()
                : RequestResponse.Fail(Error.NotFound("Diploma.NotFound", "Diploma not found or not visible"));
        }
    }
}
