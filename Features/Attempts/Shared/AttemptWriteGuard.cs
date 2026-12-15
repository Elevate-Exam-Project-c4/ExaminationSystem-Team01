using exam_system.Domain.Enums;
using exam_system.Features.Shared.Results;

namespace exam_system.Features.Attempts.Shared;

public static class AttemptWriteGuard
{
 
    public static AttemptWriteState Evaluate(AttemptStatus status, DateTime deadline, DateTime utcNow) => status switch
    {
        AttemptStatus.InProgress when deadline <= utcNow => AttemptWriteState.Expired,
        AttemptStatus.InProgress => AttemptWriteState.Allowed,
        AttemptStatus.Cancelled => AttemptWriteState.Cancelled,
        _ => AttemptWriteState.Finalized
    };

    public static bool AllowsWrite(AttemptStatus status, DateTime deadline, DateTime utcNow)
        => Evaluate(status, deadline, utcNow) == AttemptWriteState.Allowed;

    public static Error Reject(AttemptWriteState state, Guid attemptId) => state switch
    {
        AttemptWriteState.Expired => Error.Conflict(
            "Attempt.Expired",
            $"Attempt with id '{attemptId}' passed its Deadline and no longer accepts answers; it is finalized automatically."),

        AttemptWriteState.Finalized => Error.Conflict(
            "Attempt.AlreadyFinalized",
            $"Attempt with id '{attemptId}' is already finalized and no longer accepts answers."),

        AttemptWriteState.Cancelled => Error.Conflict(
            "Attempt.Cancelled",
            $"Attempt with id '{attemptId}' was cancelled and no longer accepts answers."),

        _ => throw new ArgumentOutOfRangeException(
            nameof(state), state, "Reject is only for a state that does not allow a write.")
    };

    public static string Describe(AttemptWriteState state) => state switch
    {
        AttemptWriteState.Allowed => "InProgress",
        AttemptWriteState.Expired => "Expired",
        AttemptWriteState.Finalized => "Finalized",
        AttemptWriteState.Cancelled => "Cancelled",
        _ => "Unknown"
    };
}