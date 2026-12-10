using exam_system.Domain.Enums;
using exam_system.Features.Diplomas.GetDiplomaDetail.common;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.ViewModels
{
    public class QuizSummaryViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Instructions { get; set; }
        public int QuestionCount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DurationInMinutes { get; set; }
        public decimal PassScore { get; set; }
        public decimal? BestScore { get; set; }  
        public int? RemainingAttempts { get; set; } 
        public string Availability { get; set; } = string.Empty; 
        public bool CanStart { get; set; }  
        public string? StartBlockReason { get; set; }
        public bool CanResume { get; set; }
        public Guid? ActiveAttemptId { get; set; }  


    }
}
