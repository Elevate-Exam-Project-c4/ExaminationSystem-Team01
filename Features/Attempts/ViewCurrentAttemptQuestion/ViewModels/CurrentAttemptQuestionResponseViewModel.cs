using exam_system.Features.Attempts.ViewCurrentAttemptQuestion.DTOs;

namespace exam_system.Features.Attempts.ViewCurrentAttemptQuestion.ViewModels;

public sealed record CurrentQuestionItemViewModel(
    Guid Id,
    string Text
)
{
    public static CurrentQuestionItemViewModel FromDto(CurrentQuestionItemDto dto) => new(
        dto.Id,
        dto.Text
    );
}

public sealed record CurrentQuestionOptionViewModel(
    Guid Id,
    string Text,
    int OrderIndex
)
{
    public static CurrentQuestionOptionViewModel FromDto(CurrentQuestionOptionDto dto) => new(
        dto.Id,
        dto.Text,
        dto.OrderIndex
    );
}

public sealed record CurrentAttemptQuestionResponseViewModel(
    Guid AttemptId,
    Guid QuizId,
    string QuizTitle,
    DateTime StartedAt,
    DateTime Deadline,
    DateTime ServerTime,
    int TotalQuestions,
    int AnsweredQuestionsCount,
    int CurrentQuestionNumber,
    CurrentQuestionItemViewModel CurrentQuestion,
    IReadOnlyList<CurrentQuestionOptionViewModel> Options,
    Guid? SelectedOptionId,
    bool HasNextQuestion,
    bool HasPreviousQuestion,
    int NavigationRevision,
    int AnswerRevision
)
{
    public static CurrentAttemptQuestionResponseViewModel FromDto(CurrentAttemptQuestionDto dto) => new(
        dto.AttemptId,
        dto.QuizId,
        dto.QuizTitle,
        dto.StartedAt,
        dto.Deadline,
        dto.ServerTime,
        dto.TotalQuestions,
        dto.AnsweredQuestionsCount,
        dto.CurrentQuestionNumber,
        CurrentQuestionItemViewModel.FromDto(dto.CurrentQuestion),
        dto.Options.Select(CurrentQuestionOptionViewModel.FromDto).ToList(),
        dto.SelectedOptionId,
        dto.HasNextQuestion,
        dto.HasPreviousQuestion,
        dto.NavigationRevision,
        dto.AnswerRevision
    );
}
