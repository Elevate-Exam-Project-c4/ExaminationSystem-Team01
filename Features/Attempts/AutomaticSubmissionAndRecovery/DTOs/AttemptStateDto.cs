using exam_system.Domain.Enums;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.DTOs
{
    public record AttemptStateDto(Guid AttemptId, AttemptStatus Status, DateTime Deadline);

}
