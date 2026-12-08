using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.StudentGetQuizDetail.DTOs;

namespace exam_system.Features.Quizzes.StudentGetQuizDetail.ViewModels;

public sealed record StudentQuizDetailViewModel(
    Guid Id,
    Guid DiplomaId,
    string DiplomaTitle,
    string Title,
    string? Instructions,
    DateTime StartDate,
    DateTime EndDate,
    int DurationMinutes,
    int QuestionCount,
    decimal PassScore,
    int? MaxAttempts,
    int? RemainingAttempts,
    bool IsEnrolled,
    Guid? ActiveAttemptId,
    QuizAvailability? Availability,
    DateTime ServerTimeUtc
)
{
    public static StudentQuizDetailViewModel FromDto(StudentQuizDetailDto dto) => new(
        dto.Id,
        dto.DiplomaId,
        dto.DiplomaTitle,
        dto.Title,
        dto.Instructions,
        dto.StartDate,
        dto.EndDate,
        dto.DurationMinutes,
        dto.QuestionCount,
        dto.PassScore,
        dto.MaxAttempts,
        dto.RemainingAttempts,
        dto.IsEnrolled,
        dto.ActiveAttemptId,
        dto.Availability,
        dto.ServerTimeUtc
    );
}
