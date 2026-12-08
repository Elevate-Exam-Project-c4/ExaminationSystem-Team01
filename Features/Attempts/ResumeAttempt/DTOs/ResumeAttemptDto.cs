namespace exam_system.Features.Attempts.ResumeAttempt.DTOs;

public sealed record ResumeAttemptChoiceDto(
    Guid ChoiceId,
    string Text,
    int OrderIndex
);

public sealed record ResumeAttemptQuestionDto(
    Guid QuestionId,
    int OrderIndex,
    string Text,
    Guid? SavedChoiceId,
    IReadOnlyList<ResumeAttemptChoiceDto> Choices
);

public sealed record ResumeAttemptDto(
    Guid AttemptId,
    Guid QuizId,
    string QuizTitle,
    DateTime StartTime,
    DateTime Deadline,
    int DurationMinutes,
    DateTime ServerTimeUtc,
    int TotalQuestions,
    int AnsweredCount,
    int CurrentQuestionIndex,
    bool HasPrevious,
    bool HasNext,
    int NavigationVersion,
    int SavedAnswerRevision,
    ResumeAttemptQuestionDto Question
);
