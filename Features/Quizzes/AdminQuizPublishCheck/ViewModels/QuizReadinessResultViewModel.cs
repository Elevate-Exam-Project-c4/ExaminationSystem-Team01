using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOs;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.ViewModels;

public sealed record QuizReadinessResultViewModel(
    Guid QuizId,
    bool IsReady,
    IReadOnlyList<ReadinessCheckItemViewModel> Checks)
{
    public static QuizReadinessResultViewModel FromDto(QuizReadinessResultDto dto) => new(
        QuizId: dto.QuizId,
        IsReady: dto.IsReady,
        Checks: dto.Checks
            .Select(c => new ReadinessCheckItemViewModel(c.Rule, c.Description, c.Passed, c.Details))
            .ToArray());
}

public sealed record ReadinessCheckItemViewModel(
    string Rule,
    string Description,
    bool Passed,
    string? Details);

