namespace exam_system.Features.Attempts.ViewCurrentAttemptQuestion.DTOs;

public sealed record CurrentQuestionItemDto(
    Guid Id,
    string Text
);

public sealed record CurrentQuestionOptionDto(
    Guid Id,
    string Text,
    int OrderIndex
);

public sealed record CurrentAttemptQuestionDto(
    Guid AttemptId,
    Guid QuizId,
    string QuizTitle,
    DateTime StartedAt,
    DateTime Deadline,
    DateTime ServerTime,
    int TotalQuestions,
    int AnsweredQuestionsCount,
    int CurrentQuestionNumber,
    CurrentQuestionItemDto CurrentQuestion,
    IReadOnlyList<CurrentQuestionOptionDto> Options,
    Guid? SelectedOptionId,
    bool HasNextQuestion,
    bool HasPreviousQuestion,
    int NavigationRevision,
    int AnswerRevision
);
