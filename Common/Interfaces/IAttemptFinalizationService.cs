namespace exam_system.Common.Interfaces;

public interface IAttemptFinalizationService
{
    /// <summary>
    /// Finalizes any in-progress attempts for the student whose deadline has passed.
    /// Idempotent and safe to call before eligibility checks.
    /// </summary>
    Task FinalizeExpiredAttemptsForStudentAsync(Guid studentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finalizes a specific in-progress attempt if its deadline has passed.
    /// Returns true if the attempt is finalized (either now or previously).
    /// </summary>
    Task<bool> FinalizeExpiredAttemptAsync(Guid attemptId, CancellationToken cancellationToken = default);
}
