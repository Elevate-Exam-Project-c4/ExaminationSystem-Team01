using exam_system.Features.Attempts.GetAttemptResults.DTOs;

namespace exam_system.Features.Attempts.GetAttemptResults.ViewModels
{
    public class ReviewChoiceViewModel
    {
        public Guid ChoiceId { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public bool IsSelected { get; set; }

        public static ReviewChoiceViewModel FromDto(ReviewChoiceDto c) => new()
        {
            ChoiceId = c.ChoiceId,
            Text = c.Text,
            IsCorrect = c.IsCorrect,
            IsSelected = c.IsSelected
        };
    }

    public class ReviewQuestionViewModel
    {
        public int Number { get; set; }
        public Guid QuestionId { get; set; }
        public string Text { get; set; } = string.Empty;
        public string? Explanation { get; set; }
        public bool IsAnswered { get; set; }
        public bool IsCorrect { get; set; }
        public IReadOnlyList<ReviewChoiceViewModel> Choices { get; set; } = [];

        public static ReviewQuestionViewModel FromDto(ReviewQuestionDto q) => new()
        {
            Number = q.Number,
            QuestionId = q.QuestionId,
            Text = q.Text,
            Explanation = q.Explanation,
            IsAnswered = q.IsAnswered,
            IsCorrect = q.IsCorrect,
            Choices = q.Choices.Select(ReviewChoiceViewModel.FromDto).ToList()
        };
    }

    public class AttemptResultViewModel
    {
        public Guid AttemptId { get; set; }
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal? Score { get; set; }
        public bool? Passed { get; set; }
        public decimal PassScore { get; set; }
        public int TotalQuestions { get; set; }
        public int AnsweredCount { get; set; }
        public int UnansweredCount { get; set; }
        public int CorrectCount { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public decimal? BestScore { get; set; }
        public DateTime ReviewReleaseAt { get; set; }
        public bool IsReviewAvailable { get; set; }
        public string? ReviewLockReason { get; set; }
        public IReadOnlyList<ReviewQuestionViewModel>? Review { get; set; }

        public static AttemptResultViewModel FromDto(GetAttemptResultDto d) => new()
        {
            AttemptId = d.AttemptId,
            QuizId = d.QuizId,
            QuizTitle = d.QuizTitle,
            Status = d.Status.ToString(),
            Score = d.Score,
            Passed = d.Passed,
            PassScore = d.PassScore,
            TotalQuestions = d.TotalQuestions,
            AnsweredCount = d.AnsweredCount,
            UnansweredCount = d.UnansweredCount,
            CorrectCount = d.CorrectCount,
            StartTime = d.StartTime,
            SubmittedAt = d.SubmittedAt,
            BestScore = d.BestScore,
            ReviewReleaseAt = d.ReviewReleaseAt,
            IsReviewAvailable = d.IsReviewAvailable,
            ReviewLockReason = d.ReviewLockReason?.ToString(),
            Review = d.Review?.Select(ReviewQuestionViewModel.FromDto).ToList()
        };
    }
}
