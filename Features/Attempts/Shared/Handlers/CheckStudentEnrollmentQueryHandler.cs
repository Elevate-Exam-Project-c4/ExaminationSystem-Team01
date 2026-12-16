using exam_system.Domain.Entities.Enroll;
using exam_system.Features.Attempts.Shared.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.Shared.Handlers;

public sealed class CheckStudentEnrollmentQueryHandler : IRequestHandler<CheckStudentEnrollmentQuery, RequestResponse<bool>>
{
    private readonly IGenericRepository<Enrollment> _enrollmentRepository;

    public CheckStudentEnrollmentQueryHandler(IGenericRepository<Enrollment> enrollmentRepository)
    {
        _enrollmentRepository = enrollmentRepository;
    }

    public async Task<RequestResponse<bool>> Handle(CheckStudentEnrollmentQuery request, CancellationToken cancellationToken)
    {
        var isEnrolled = await _enrollmentRepository.GetAllAsNoTracking()
            .AnyAsync(e => e.StudentId == request.StudentId && e.DiplomaId == request.DiplomaId, cancellationToken);

        return RequestResponse<bool>.OK(isEnrolled);
    }
}
