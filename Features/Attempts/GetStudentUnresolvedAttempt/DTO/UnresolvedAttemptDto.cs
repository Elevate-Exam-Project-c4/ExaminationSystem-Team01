namespace exam_system.Features.Attempts.GetStudentUnresolvedAttempt.DTO
{
    public class UnresolvedAttemptDto
    {
        public Guid AttemptId { get; set; }
        public Guid QuizId { get; set; }
        public DateTime Deadline { get; set; }
    }
}
