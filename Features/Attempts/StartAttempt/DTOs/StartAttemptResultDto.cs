namespace exam_system.Features.Attempts.StartAttempt.DTOs;

public sealed record StartAttemptResultDto(
    Guid AttemptId,
    bool IsNewAttempt
);
