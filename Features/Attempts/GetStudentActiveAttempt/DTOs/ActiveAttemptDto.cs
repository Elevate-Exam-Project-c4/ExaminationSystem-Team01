namespace exam_system.Features.Attempts.GetStudentActiveAttempt.DTOs
{
    public class ActiveAttemptDto  // will be returned from GetStudentActiveAttemptQuery and passed to
                                   // GetDiplomaDetailQuery 
    {
        public Guid AttemptId { get; set; }
        public Guid QuizId { get; set; }
        public DateTime Deadline { get; set; }
    }
}
