namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOs;

public sealed record QuizReadinessResultDto(
    Guid QuizId,
    bool IsReady,
    IReadOnlyList<ReadinessCheckItemDto> Checks);

public sealed record ReadinessCheckItemDto(
    string Rule,
    string Description,
    bool Passed,
    string? Details = null);
