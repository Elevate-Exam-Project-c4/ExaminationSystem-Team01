using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Examination_Assessment
{
    public class AttemptFinalizationSchedule : BaseEntity
    {
        public Guid AttemptId { get; set; }

        public DateTime DueAt { get; set; }

        public int Failures { get; set; }

        public DateTime? LastErrorAt { get; set; }

        public DateTime? NextRetryAt { get; set; }

        public QuizAttempt Attempt { get; set; } = null!;

        public static AttemptFinalizationSchedule For(QuizAttempt attempt)
        {
            ArgumentNullException.ThrowIfNull(attempt);

            return new AttemptFinalizationSchedule
            {
                AttemptId = attempt.Id,
                DueAt = attempt.Deadline
            };
        }
    }
}