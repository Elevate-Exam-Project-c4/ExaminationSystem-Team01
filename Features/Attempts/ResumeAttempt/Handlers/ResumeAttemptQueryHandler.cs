using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Attempts.ResumeAttempt.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.ResumeAttempt.Handlers;

public sealed class ResumeAttemptQueryHandler : IRequestHandler<ResumeAttemptQuery, RequestResponse<ResumeAttemptDto>>
{
    private readonly IGenericRepository<QuizAttempt> _attemptRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAttemptFinalizationService _finalizationService;

    public ResumeAttemptQueryHandler(
        IGenericRepository<QuizAttempt> attemptRepository,
        ICurrentUserService currentUserService,
        IAttemptFinalizationService finalizationService)
    {
        _attemptRepository = attemptRepository;
        _currentUserService = currentUserService;
        _finalizationService = finalizationService;
    }

    public async Task<RequestResponse<ResumeAttemptDto>> Handle(ResumeAttemptQuery request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(_currentUserService.UserId, out var studentId))
            return RequestResponse<ResumeAttemptDto>.Fail(
                Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

        var finalized = await _finalizationService.FinalizeExpiredAttemptAsync(request.AttemptId, cancellationToken);

        var attempt = await _attemptRepository.GetAllAsNoTracking()
            .Where(a => a.Id == request.AttemptId && a.StudentId == studentId)
            .Select(a => new
            {
                a.Id,
                a.QuizId,
                a.QuizTitleSnapshot,
                a.Status,
                a.StartTime,
                a.Deadline,
                DurationMinutes = a.Quiz.DurationMinutes,
                a.CurrentQuestionIndex,
                a.NavigationVersion,
                TotalQuestions = a.AttemptQuestions.Count,
                AnsweredCount = a.AttemptQuestions.Count(aq => aq.Answer != null && aq.Answer.SelectedChoiceId != null),
                CurrentQuestion = a.AttemptQuestions
                    .Where(aq => aq.OrderIndex == a.CurrentQuestionIndex)
                    .Select(aq => new
                    {
                        aq.QuestionId,
                        aq.OrderIndex,
                        aq.Text,
                        SavedChoiceId = aq.Answer != null ? aq.Answer.SelectedChoiceId : null,
                        HasAnswer = aq.Answer != null && aq.Answer.SelectedChoiceId != null,
                        Choices = aq.AttemptQuestionChoices
                            .OrderBy(c => c.OrderIndex)
                            .Select(c => new ResumeAttemptChoiceDto(c.ChoiceId, c.Text, c.OrderIndex))
                            .ToList()
                    })
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (attempt is null)
            return RequestResponse<ResumeAttemptDto>.Fail(
                Error.NotFound("Attempt.NotFound", $"Attempt with id '{request.AttemptId}' was not found."));

        if (finalized || attempt.Status != AttemptStatus.InProgress)
            return RequestResponse<ResumeAttemptDto>.Fail(
                Error.Conflict("Attempt.AlreadyFinalized", "This attempt has already ended."));

        if (attempt.CurrentQuestion is null)
            return RequestResponse<ResumeAttemptDto>.Fail(
                Error.Conflict("Attempt.InvalidPosition", "Current question could not be found for this attempt."));

        var utcNow = DateTime.UtcNow;
        var startUtc = DateTime.SpecifyKind(attempt.StartTime, DateTimeKind.Utc);
        var deadlineUtc = DateTime.SpecifyKind(attempt.Deadline, DateTimeKind.Utc);

        var dto = new ResumeAttemptDto(
            AttemptId: attempt.Id,
            QuizId: attempt.QuizId,
            QuizTitle: attempt.QuizTitleSnapshot,
            StartTime: startUtc,
            Deadline: deadlineUtc,
            DurationMinutes: attempt.DurationMinutes,
            ServerTimeUtc: utcNow,
            TotalQuestions: attempt.TotalQuestions,
            AnsweredCount: attempt.AnsweredCount,
            CurrentQuestionIndex: attempt.CurrentQuestionIndex,
            HasPrevious: attempt.CurrentQuestionIndex > 0,
            HasNext: attempt.CurrentQuestionIndex < attempt.TotalQuestions - 1,
            NavigationVersion: attempt.NavigationVersion,
            SavedAnswerRevision: attempt.CurrentQuestion.HasAnswer ? 1 : 0,
            Question: new ResumeAttemptQuestionDto(
                QuestionId: attempt.CurrentQuestion.QuestionId,
                OrderIndex: attempt.CurrentQuestion.OrderIndex,
                Text: attempt.CurrentQuestion.Text,
                SavedChoiceId: attempt.CurrentQuestion.SavedChoiceId,
                Choices: attempt.CurrentQuestion.Choices
            ));

        return RequestResponse<ResumeAttemptDto>.OK(dto);
    }
}
