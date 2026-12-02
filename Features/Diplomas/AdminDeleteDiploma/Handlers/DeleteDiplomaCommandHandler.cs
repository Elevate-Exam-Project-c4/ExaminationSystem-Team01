using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Diplomas.AdminDeleteDiploma.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.AdminDeleteDiploma.Handlers
{
    public class DeleteDiplomaCommandHandler : IRequestHandler<DeleteDiplomaCommand, RequestResponse>
    {
        private readonly IGenericRepository<Diploma> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteDiplomaCommandHandler(IGenericRepository<Diploma> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse> Handle(DeleteDiplomaCommand request, CancellationToken cancellationToken)
        {
            var diploma = await _repository.GetByIdAsync(request.DiplomaId, cancellationToken);
            if (diploma == null)
            {
                return RequestResponse.Fail(
                    Error.NotFound("Diploma.NotFound", "No Diploma with this id exists")
                    );
            }

            var hasActiveEnrollment = await _repository.GetAllAsNoTracking()
                .Where(d => d.Id == request.DiplomaId)
                .AnyAsync(d => d.Enrollments.Any(e => !e.IsDeleted), cancellationToken);

            if (hasActiveEnrollment)
            {
                return RequestResponse.Fail(
                    Error.Validation("Diploma.HasActiveEnrollments", "Cannot delete diploma with active enrollments")
                    );
            }

            _repository.Delete(diploma);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse.OK();
        }
    }
}
