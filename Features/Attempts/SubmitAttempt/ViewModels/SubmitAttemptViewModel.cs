using exam_system.Domain.Enums;
using exam_system.Features.Attempts.SubmitAttempt.DTOs;

namespace exam_system.Features.Attempts.SubmitAttempt.ViewModels
{
    public  record SubmitAttemptViewModel(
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
        DateTime ReviewReleaseAt)
    {
        public static SubmitAttemptViewModel FromDto(AttemptSubmissionSummaryDto dto) => new(
            AttemptId: dto.AttemptId,
            Status: dto.Status,
            Score: dto.Score,
            Passed: dto.Passed,
            PassThreshold: dto.PassThreshold,
            TotalQuestions: dto.TotalQuestions,
            AnsweredQuestions: dto.AnsweredQuestions,
            UnansweredQuestions: dto.UnansweredQuestions,
            SubmittedAt: dto.SubmittedAt,
            BestFinalizedScore: dto.BestFinalizedScore,
            DetailedReviewAvailable: dto.DetailedReviewAvailable,
            ReviewReleaseAt: dto.ReviewReleaseAt);
    }
}
