using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.GetCurrentAttemptQuestion.DTOs;
using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.Shared;

internal sealed record AttemptSnapshotReadModel(
    Guid Id,
    Guid StudentId,
    Guid QuizId,
    string QuizTitleSnapshot,
    AttemptStatus Status,
    DateTime StartTime,
    DateTime Deadline,
    int CurrentQuestionIndex,
    int NavigationVersion,
    int TotalQuestions,
    int AnsweredQuestionsCount,
    AttemptCurrentQuestionReadModel? CurrentQuestion
);

internal sealed record AttemptCurrentQuestionReadModel(
    Guid QuestionId,
    string Text,
    Guid? SelectedOptionId,
    int AnswerRevision,
    IReadOnlyList<AttemptQuestionOptionDto> Options
);

internal static class AttemptSnapshotReader
{
    public static Task<AttemptSnapshotReadModel?> ReadAsync(IGenericRepository<QuizAttempt> attemptRepository, Guid attemptId, CancellationToken cancellationToken)
        => attemptRepository.GetAllAsNoTracking()
            .Where(a => a.Id == attemptId)
            .Select(a => new AttemptSnapshotReadModel(
                a.Id,
                a.StudentId,
                a.QuizId,
                a.QuizTitleSnapshot,
                a.Status,
                a.StartTime,
                a.Deadline,
                a.CurrentQuestionIndex,
                a.NavigationVersion,
                a.AttemptQuestions.Count(),
                a.AttemptQuestions.Count(q => q.Answer != null && q.Answer.SelectedChoiceId != null),
                a.AttemptQuestions
                    .Where(q => q.OrderIndex == a.CurrentQuestionIndex)
                    .Select(q => new AttemptCurrentQuestionReadModel(
                        q.QuestionId,
                        q.Text,
                        q.Answer != null ? q.Answer.SelectedChoiceId : (Guid?)null,
                        q.Answer != null ? q.Answer.AnswerRevision : 0,
                        q.AttemptQuestionChoices
                            .OrderBy(c => c.OrderIndex)
                            .Select(c => new AttemptQuestionOptionDto(
                                c.ChoiceId,
                                c.Text,
                                c.OrderIndex))
                            .ToList()))
                    .FirstOrDefault()))
            .FirstOrDefaultAsync(cancellationToken);
}
