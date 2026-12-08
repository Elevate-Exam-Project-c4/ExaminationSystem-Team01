using exam_system.Features.Attempts.ResumeAttempt.DTOs;

namespace exam_system.Features.Attempts.ResumeAttempt.ViewModels;

public sealed record ResumeAttemptChoiceViewModel(
    Guid ChoiceId,
    string Text,
    int OrderIndex
);

public sealed record ResumeAttemptQuestionViewModel(
    Guid QuestionId,
    int OrderIndex,
    string Text,
    Guid? SavedChoiceId,
    IReadOnlyList<ResumeAttemptChoiceViewModel> Choices
);

public sealed record ResumeAttemptViewModel(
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
    ResumeAttemptQuestionViewModel Question
)
{
    public static ResumeAttemptViewModel FromDto(ResumeAttemptDto dto) => new(
        dto.AttemptId,
        dto.QuizId,
        dto.QuizTitle,
        dto.StartTime,
        dto.Deadline,
        dto.DurationMinutes,
        dto.ServerTimeUtc,
        dto.TotalQuestions,
        dto.AnsweredCount,
        dto.CurrentQuestionIndex,
        dto.HasPrevious,
        dto.HasNext,
        dto.NavigationVersion,
        dto.SavedAnswerRevision,
        new ResumeAttemptQuestionViewModel(
            dto.Question.QuestionId,
            dto.Question.OrderIndex,
            dto.Question.Text,
            dto.Question.SavedChoiceId,
            dto.Question.Choices
                .Select(c => new ResumeAttemptChoiceViewModel(c.ChoiceId, c.Text, c.OrderIndex))
                .ToList()
        )
    );
}
