namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.DTOs
{
    public  record FinalizeOverdueAttemptsResultDto(
        int ExaminedAttempts,
        int FinalizedAttempts,
        int AlreadyFinalizedAttempts,
        int FailedAttempts);
}
