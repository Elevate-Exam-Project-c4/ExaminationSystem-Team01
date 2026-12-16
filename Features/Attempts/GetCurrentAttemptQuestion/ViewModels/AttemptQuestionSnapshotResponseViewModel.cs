using exam_system.Features.Attempts.GetCurrentAttemptQuestion.DTOs;

namespace exam_system.Features.Attempts.GetCurrentAttemptQuestion.ViewModels;

public sealed record AttemptQuestionSnapshotResponseViewModel(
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
    AttemptQuestionItemViewModel CurrentQuestion,
    IReadOnlyList<AttemptQuestionOptionViewModel> Options,
    Guid? SelectedOptionId,
    bool HasNextQuestion,
    bool HasPreviousQuestion,
    int NavigationRevision,
    int AnswerRevision
)
{
    public static AttemptQuestionSnapshotResponseViewModel FromDto(AttemptQuestionSnapshotDto dto) => new(
        dto.AttemptId,
        dto.QuizId,
        dto.QuizTitle,
        dto.StartedAt,
        dto.Deadline,
        dto.DurationMinutes,
        dto.ServerTime,
        dto.TotalQuestions,
        dto.AnsweredQuestionsCount,
        dto.CurrentQuestionNumber,
        AttemptQuestionItemViewModel.FromDto(dto.CurrentQuestion),
        dto.Options.Select(AttemptQuestionOptionViewModel.FromDto).ToList(),
        dto.SelectedOptionId,
        dto.HasNextQuestion,
        dto.HasPreviousQuestion,
        dto.NavigationRevision,
        dto.AnswerRevision
    );
}

public sealed record AttemptQuestionItemViewModel(
    Guid Id,
    string Text
)
{
    public static AttemptQuestionItemViewModel FromDto(AttemptQuestionItemDto dto) => new(
        dto.Id,
        dto.Text
    );
}

public sealed record AttemptQuestionOptionViewModel(
    Guid Id,
    string Text,
    int OrderIndex
)
{
    public static AttemptQuestionOptionViewModel FromDto(AttemptQuestionOptionDto dto) => new(
        dto.Id,
        dto.Text,
        dto.OrderIndex
    );
}
