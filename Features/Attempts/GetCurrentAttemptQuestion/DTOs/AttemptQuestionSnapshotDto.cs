namespace exam_system.Features.Attempts.GetCurrentAttemptQuestion.DTOs;

public sealed record AttemptQuestionSnapshotDto(
    Guid AttemptId,
    Guid QuizId,
    string QuizTitle,
    DateTime StartedAt,
    DateTime Deadline,
    int DurationMinutes,
    DateTime ServerTime,
    int TotalQuestions,
    int AnsweredQuestionsCount,
    int CurrentQuestionNumber,
    AttemptQuestionItemDto CurrentQuestion,
    IReadOnlyList<AttemptQuestionOptionDto> Options,
    Guid? SelectedOptionId,
    bool HasNextQuestion,
    bool HasPreviousQuestion,
    int NavigationRevision,
    int AnswerRevision
);

public sealed record AttemptQuestionItemDto(
    Guid Id,
    string Text
);

public sealed record AttemptQuestionOptionDto(
    Guid Id,
    string Text,
    int OrderIndex
);
