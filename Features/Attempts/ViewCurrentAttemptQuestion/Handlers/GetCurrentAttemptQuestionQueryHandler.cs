using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.ViewCurrentAttemptQuestion.DTOs;
using exam_system.Features.Attempts.ViewCurrentAttemptQuestion.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.ViewCurrentAttemptQuestion.Handlers;

public sealed class GetCurrentAttemptQuestionQueryHandler
    : IRequestHandler<GetCurrentAttemptQuestionQuery, RequestResponse<CurrentAttemptQuestionDto>>
{
    private readonly IGenericRepository<QuizAttempt> _attemptRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetCurrentAttemptQuestionQueryHandler(
        IGenericRepository<QuizAttempt> attemptRepository,
        ICurrentUserService currentUserService)
    {
        _attemptRepository = attemptRepository;
        _currentUserService = currentUserService;
    }

    public async Task<RequestResponse<CurrentAttemptQuestionDto>> Handle(
        GetCurrentAttemptQuestionQuery request,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(_currentUserService.UserId, out var studentId) || studentId == Guid.Empty)
            return RequestResponse<CurrentAttemptQuestionDto>.Fail(
                Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

        var serverTime = DateTime.UtcNow;

        var attemptData = await _attemptRepository.GetAllAsNoTracking()
            .Where(a => a.Id == request.AttemptId)
            .Select(a => new
            {
                a.Id,
                a.StudentId,
                a.QuizId,
                a.QuizTitleSnapshot,
                a.Status,
                a.StartTime,
                a.Deadline,
                a.CurrentQuestionIndex,
                a.NavigationVersion,
                TotalQuestions = a.AttemptQuestions.Count(),
                AnsweredQuestionsCount = a.AttemptQuestions.Count(q => q.Answer != null && q.Answer.SelectedChoiceId != null),
                CurrentQuestion = a.AttemptQuestions
                    .Where(q => q.OrderIndex == a.CurrentQuestionIndex)
                    .Select(q => new
                    {
                        q.QuestionId,
                        q.Text,
                        SelectedOptionId = q.Answer != null ? q.Answer.SelectedChoiceId : null,
                        Options = q.AttemptQuestionChoices
                            .OrderBy(c => c.OrderIndex)
                            .Select(c => new CurrentQuestionOptionDto(
                                c.ChoiceId,
                                c.Text,
                                c.OrderIndex))
                            .ToList()
                    })
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (attemptData is null)
            return RequestResponse<CurrentAttemptQuestionDto>.Fail(
                Error.NotFound("Attempt.NotFound", $"Attempt with id '{request.AttemptId}' was not found."));

        if (attemptData.StudentId != studentId)
            return RequestResponse<CurrentAttemptQuestionDto>.Fail(
                Error.Forbidden("Attempt.Forbidden", "You do not have permission to access this attempt."));

        if (attemptData.Status != AttemptStatus.InProgress)
            return RequestResponse<CurrentAttemptQuestionDto>.Fail(
                Error.Conflict("Attempt.NotActive", "This quiz attempt is no longer active."));

        var deadlineUtc = DateTime.SpecifyKind(attemptData.Deadline, DateTimeKind.Utc);
        if (serverTime >= deadlineUtc)
            return RequestResponse<CurrentAttemptQuestionDto>.Fail(
                Error.Conflict("Attempt.Expired", "The deadline for this quiz attempt has passed."));

        if (attemptData.TotalQuestions == 0 || attemptData.CurrentQuestion is null)
            return RequestResponse<CurrentAttemptQuestionDto>.Fail(
                Error.NotFound("Attempt.QuestionNotFound", "The current question for this attempt was not found."));

        var startedAtUtc = DateTime.SpecifyKind(attemptData.StartTime, DateTimeKind.Utc);

        return RequestResponse<CurrentAttemptQuestionDto>.OK(new CurrentAttemptQuestionDto(
            AttemptId: attemptData.Id,
            QuizId: attemptData.QuizId,
            QuizTitle: attemptData.QuizTitleSnapshot,
            StartedAt: startedAtUtc,
            Deadline: deadlineUtc,
            ServerTime: serverTime,
            TotalQuestions: attemptData.TotalQuestions,
            AnsweredQuestionsCount: attemptData.AnsweredQuestionsCount,
            CurrentQuestionNumber: attemptData.CurrentQuestionIndex + 1,
            CurrentQuestion: new CurrentQuestionItemDto(
                attemptData.CurrentQuestion.QuestionId,
                attemptData.CurrentQuestion.Text),
            Options: attemptData.CurrentQuestion.Options,
            SelectedOptionId: attemptData.CurrentQuestion.SelectedOptionId,
            HasNextQuestion: attemptData.CurrentQuestionIndex < attemptData.TotalQuestions - 1,
            HasPreviousQuestion: attemptData.CurrentQuestionIndex > 0,
            NavigationRevision: attemptData.NavigationVersion,
            AnswerRevision: attemptData.AnswerVersion
        ));
    }
}
