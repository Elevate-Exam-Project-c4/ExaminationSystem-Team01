namespace exam_system.Features.Attempts.StartAttempt.DTOs;

public sealed record PublishedQuizForStartDto(
    Guid Id,
    Guid DiplomaId,
    string Title,
    DateTime StartDate,
    DateTime EndDate,
    int DurationMinutes,
    decimal PassScore,
    int? MaxAttempts
);

public sealed record ActiveAttemptSummaryDto(
    Guid Id,
    Guid QuizId,
    DateTime Deadline
);

public sealed record QuizQuestionSnapshotChoiceDto(
    Guid ChoiceId,
    string Text,
    bool IsCorrect
);

public sealed record QuizQuestionSnapshotSourceDto(
    Guid QuestionId,
    string Text,
    string? Explanation,
    IReadOnlyList<QuizQuestionSnapshotChoiceDto> Choices
);

public sealed record CreatedAttemptDto(
    Guid AttemptId,
    DateTime DeadlineUtc,
    bool IsNewAttempt
);
