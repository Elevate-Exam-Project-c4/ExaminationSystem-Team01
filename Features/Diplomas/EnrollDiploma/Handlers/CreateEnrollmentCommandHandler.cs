using exam_system.Domain.Entities.Enroll;
using exam_system.Features.Diplomas.EnrollDiploma.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.EnrollDiploma.Handlers
{
    public class CreateEnrollmentCommandHandler : IRequestHandler<CreateEnrollmentCommand, RequestResponse<Guid>>
    {
        private readonly IGenericRepository<Enrollment> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateEnrollmentCommandHandler(IGenericRepository<Enrollment> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse<Guid>> Handle(CreateEnrollmentCommand request, CancellationToken cancellationToken)
        {
            // Friendly check for the normal duplicate case.
            var alreadyEnrolled = await _repository.GetAllAsNoTracking()
                .AnyAsync(e => e.StudentId == request.StudentId && e.DiplomaId == request.DiplomaId, cancellationToken);

            if (alreadyEnrolled)
                return RequestResponse<Guid>.Fail(Error.Conflict("Enrollment.Conflict", "Student already enrolled in diploma"));

            var enrollment = new Enrollment
            {
                StudentId = request.StudentId,
                DiplomaId = request.DiplomaId,
                CreatedAt = DateTime.UtcNow
            };

            _repository.Add(enrollment);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when(IsUniqueViolation(ex))
            {
                // Two simultaneous requests both passed the check above. The unique index on
                // (StudentId, DiplomaId) lets exactly one insert win; the loser gets the same 409.
                return RequestResponse<Guid>.Fail(Error.Conflict("Enrollment.Conflict", "Student already enrolled in diploma"));
            }

            return RequestResponse<Guid>.OK(enrollment.Id);
        }

        // SQL Server: 2601 = duplicate key in a unique index, 2627 = unique constraint violation.
        private static bool IsUniqueViolation(DbUpdateException ex)
            => ex.InnerException is SqlException { Number: 2601 or 2627 };
        }
}
