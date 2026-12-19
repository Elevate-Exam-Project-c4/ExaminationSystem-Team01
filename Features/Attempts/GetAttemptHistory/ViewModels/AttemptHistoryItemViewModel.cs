using exam_system.Features.Attempts.GetAttemptHistory.DTOs;
using exam_system.Features.Shared;

namespace exam_system.Features.Attempts.GetAttemptHistory.ViewModels
{
    public class AttemptHistoryItemViewModel
    {
        public Guid AttemptId { get; set; }
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal? Score { get; set; }
        public bool? Passed { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime Deadline { get; set; }
        public bool CanResume { get; set; }
        public decimal? QuizBestScore { get; set; }
        public DateTime ReviewReleaseAt { get; set; }
        public bool IsReviewAvailable { get; set; }

        public static AttemptHistoryItemViewModel FromDto(AttemptHistoryItemDto a) => new()
        {
            AttemptId = a.AttemptId,
            QuizId = a.QuizId,
            QuizTitle = a.QuizTitle,
            Status = a.Status.ToString(),
            Score = a.Score,
            Passed = a.Passed,
            StartTime = a.StartTime,
            SubmittedAt = a.SubmittedAt,
            Deadline = a.Deadline,
            CanResume = a.CanResume,
            QuizBestScore = a.QuizBestScore,
            ReviewReleaseAt = a.ReviewReleaseAt,
            IsReviewAvailable = a.IsReviewAvailable
        };

        // DTO page -> ViewModel page, keeping the paging numbers. Passed to ResultMapper.Map as the mapping function.
        public static PaginatedResult<AttemptHistoryItemViewModel> FromPage(PaginatedResult<AttemptHistoryItemDto> page) => new()
        {
            Items = page.Items.Select(FromDto).ToList(),
            PageNumber = page.PageNumber,
            PageSize = page.PageSize,
            TotalCount = page.TotalCount
        };
    }
}