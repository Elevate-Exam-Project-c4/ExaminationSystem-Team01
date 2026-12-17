using exam_system.Common.Audit;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers;

public sealed class FinalizeAttemptsCommandHandler(IGenericRepository<QuizAttempt> repository)
    : IRequestHandler<FinalizeAttemptsCommand, RequestResponse<int>>
{
    public async Task<RequestResponse<int>> Handle(
        FinalizeAttemptsCommand request, CancellationToken cancellationToken)
    {
        if (request.AttemptId == Guid.Empty || request.ActingStudentId == Guid.Empty ||
            (request.ActingStudentId.HasValue && !request.AttemptId.HasValue))
        {
            return RequestResponse<int>.Fail(
                Error.Validation("Attempt.InvalidFinalizationTarget", "A manual finalization requires a valid attempt and student ID."));
        }

        var utcNow = DateTime.UtcNow;
        var candidates = repository.GetAll().Where(a => a.Status == AttemptStatus.InProgress);

        if (request.AttemptId is Guid attemptId)
            candidates = candidates.Where(a => a.Id == attemptId);

        if (request.ActingStudentId is Guid studentId)
            candidates = candidates.Where(a => a.StudentId == studentId);
        else
            candidates = candidates.Where(a => a.Deadline <= utcNow);

        var updated = await AttemptFinalizationUpdate.ExecuteAsync(
            candidates, utcNow, request.ActingStudentId?.ToString() ?? AuditActors.System, cancellationToken);

        // The recurring path ends here, including when no attempts are due: one SQL statement.
        // A specific no-op is diagnosed only when needed, preserving the HTTP error semantics.
        if (!request.AttemptId.HasValue || updated > 0)
            return RequestResponse<int>.OK(updated);

        var attempt = await repository.GetAllAsNoTracking()
            .Where(a => a.Id == request.AttemptId.Value)
            .Select(a => new { a.StudentId, a.Status, a.Deadline, HasQuestions = a.AttemptQuestions.Any() })
            .FirstOrDefaultAsync(cancellationToken);

        if (attempt is null)
            return RequestResponse<int>.Fail(Error.NotFound("Attempt.NotFound", "The attempt was not found."));

        if (request.ActingStudentId.HasValue && attempt.StudentId != request.ActingStudentId.Value)
            return RequestResponse<int>.Fail(Error.Forbidden("Attempt.Forbidden", "This attempt belongs to another student."));

        if (attempt.Status is AttemptStatus.Submitted or AttemptStatus.TimedOut)
            return RequestResponse<int>.OK(0);

        if (attempt.Status == AttemptStatus.Cancelled)
            return RequestResponse<int>.Fail(Error.Conflict("Attempt.Cancelled", "A cancelled attempt cannot be submitted."));

        if (attempt.Status != AttemptStatus.InProgress)
            return RequestResponse<int>.Fail(Error.Conflict("Attempt.InvalidStatus", "The attempt cannot be submitted from its current status."));

        if (!attempt.HasQuestions)
            return RequestResponse<int>.Fail(Error.Conflict("Attempt.NoQuestions", "The attempt has no questions to grade."));

        if (!request.ActingStudentId.HasValue && attempt.Deadline > utcNow)
            return RequestResponse<int>.Fail(Error.Conflict("Attempt.NotDue", "The attempt is not due yet."));

        return RequestResponse<int>.Fail(Error.Conflict("Attempt.FinalizationConflict", "The attempt was not finalized. Please retry."));
    }
}
