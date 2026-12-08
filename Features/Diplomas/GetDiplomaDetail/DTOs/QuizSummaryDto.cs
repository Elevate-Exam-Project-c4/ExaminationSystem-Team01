using exam_system.Domain.Enums;
using exam_system.Features.Diplomas.GetDiplomaDetail.common;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.DTOs
{
    public class QuizSummaryDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Instructions { get; set; }
        public int QuestionCount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DurationInMinutes { get; set; }
        public decimal PassScore { get; set; }
        public decimal? BestScore { get; set; }  // best finalized score
        public int? RemainingAttempts { get; set; }  // null means unlimited attempts
        public QuizAvailability Availability { get; set; }
        public bool CanStart { get; set; }  // true if the student can start the quiz now
        public StartBlockReason? StartBlockReason { get; set; }
        public bool CanResume { get; set; }
        public Guid? ActiveAttemptId { get; set; }  // the id of the attempt to resume


    }
}
