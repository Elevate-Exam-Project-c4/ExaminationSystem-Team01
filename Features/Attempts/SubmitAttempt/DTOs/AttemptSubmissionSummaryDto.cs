using exam_system.Domain.Enums;

namespace exam_system.Features.Attempts.SubmitAttempt.DTOs
{
    public  record AttemptSubmissionSummaryDto(
        Guid AttemptId,
        AttemptStatus Status,
        decimal Score,
        bool Passed,
        decimal PassThreshold,
        int TotalQuestions,
        int AnsweredQuestions,
        int UnansweredQuestions,
        DateTime SubmittedAt,
        decimal? BestFinalizedScore,
        bool DetailedReviewAvailable,
        DateTime ReviewReleaseAt
        );
}
