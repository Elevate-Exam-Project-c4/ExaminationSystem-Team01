using exam_system.Features.Analytics.GetQuizPerformanceAnalytics.Dto;

namespace exam_system.Features.Analytics.GetQuizPerformanceAnalytics.ViewModel
{
    public class QuizPerformanceAnalyticsViewModel
    {
        public int TotalAttempts { get; set; }
        public IReadOnlyList<QuizPassRateDto> QuizPassRates { get; set; }
        public IReadOnlyList<WeakQuestionDto> WeakQuestions { get; set; }
    }
}
