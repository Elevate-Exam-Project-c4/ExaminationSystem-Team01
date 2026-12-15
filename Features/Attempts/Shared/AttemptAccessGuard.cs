using exam_system.Common.Interfaces;
using exam_system.Domain.Enums;
using exam_system.Features.Shared.Results;

namespace exam_system.Features.Attempts.Shared;

internal static class AttemptAccessGuard
{
    public static bool TryGetStudentId(ICurrentUserService currentUserService, out Guid studentId)
        => Guid.TryParse(currentUserService.UserId, out studentId);

    public static Error UnauthorizedError()
        => Error.Unauthorized("Student.Unauthorized", "You are not authenticated.");

    public static Error NotFoundError(Guid attemptId)
        => Error.NotFound("Attempt.NotFound", $"Attempt with id '{attemptId}' was not found.");

    public static Error? ValidateActiveAttemptAccess(Guid attemptStudentId, Guid studentId, AttemptStatus status, DateTime deadline, DateTime utcNow)
    {
        if (attemptStudentId != studentId)
            return Error.Forbidden("Attempt.Forbidden", "You do not have permission to access this attempt.");

        if (status == AttemptStatus.TimedOut)
            return Error.Conflict("Attempt.TimedOut", "This quiz attempt has timed out.");

        if (status != AttemptStatus.InProgress)
            return Error.Conflict("Attempt.InvalidStatus", "This attempt is no longer in progress.");

        if (deadline <= utcNow)
            return Error.Conflict("Attempt.Expired", "This quiz attempt has expired.");

        return null;
    }
}