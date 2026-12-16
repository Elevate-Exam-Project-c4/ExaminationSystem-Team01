using exam_system.Domain.Enums;

namespace exam_system.Features.QuizAttempts.GetQuizAttemptById.DTOs
{
    public class GetQuizAttemptByIdDTO
    {
        public Guid StudentId { get; set; }
        public Guid AttemptId { get; set; }
        public AttemptStatus Status { get; set; }
        public DateTime Deadline { get; set; }
        public int CurrentQuestionIndex { get; set; }
    }
}
