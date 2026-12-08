namespace exam_system.Common.Interfaces;

public interface IAttemptAutoSubmissionScheduler
{
    /// <summary>
    /// Schedules automatic submission once for the given attempt at its UTC deadline.
    /// Subsequent calls for the same attemptId are ignored.
    /// </summary>
    void ScheduleAutoSubmission(Guid attemptId, DateTime deadlineUtc);

    /// <summary>
    /// Cancels a pending scheduled auto-submission (e.g. after manual or expired finalization).
    /// </summary>
    void CancelScheduledAutoSubmission(Guid attemptId);
}
