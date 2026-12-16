using exam_system.Features.Attempts.StartAttempt.DTOs;

namespace exam_system.Features.Attempts.StartAttempt.ViewModels;

public sealed record StartAttemptResponseViewModel(
    Guid AttemptId
)
{
    public static StartAttemptResponseViewModel FromDto(StartAttemptResultDto dto) => new(
        dto.AttemptId
    );
}
