namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOs;

public sealed record QuizReadinessData(
    Guid Id,
    string Title,
    DateTime StartDate,
    DateTime EndDate,
    int DurationMinutes,
    decimal PassScore,
    int? MaxAttempts,
    IReadOnlyList<ReadinessQuestionData> Questions);

public sealed record ReadinessQuestionData(
    Guid QuestionId,
    int OrderIndex,
    bool IsDeleted,
    string? Text,
    IReadOnlyList<ReadinessChoiceData> Choices);

public sealed record ReadinessChoiceData(
    Guid ChoiceId,
    int OrderIndex,
    bool IsCorrect,
    bool IsDeleted,
    string? Text);
