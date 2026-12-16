using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Features.Attempts.GetCurrentAttemptQuestion.DTOs;
using exam_system.Features.Attempts.GetCurrentAttemptQuestion.Queries;
using exam_system.Features.Attempts.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Attempts.GetCurrentAttemptQuestion.Handlers;

public sealed class GetCurrentAttemptQuestionQueryHandler: IRequestHandler<GetCurrentAttemptQuestionQuery, RequestResponse<AttemptQuestionSnapshotDto>>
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

    public async Task<RequestResponse<AttemptQuestionSnapshotDto>> Handle(GetCurrentAttemptQuestionQuery request, CancellationToken cancellationToken)
    {
        if (!AttemptAccessGuard.TryGetStudentId(_currentUserService, out var studentId))
            return RequestResponse<AttemptQuestionSnapshotDto>.Fail(AttemptAccessGuard.UnauthorizedError());

        var serverTime = DateTime.UtcNow;

        var attemptData = await AttemptSnapshotReader.ReadAsync(_attemptRepository, request.AttemptId, cancellationToken);
        if (attemptData is null)
            return RequestResponse<AttemptQuestionSnapshotDto>.Fail(AttemptAccessGuard.NotFoundError(request.AttemptId));

        var accessError = AttemptAccessGuard.ValidateActiveAttemptAccess(attemptData.StudentId, studentId, attemptData.Status, attemptData.Deadline, serverTime);

        if (accessError is not null)
            return RequestResponse<AttemptQuestionSnapshotDto>.Fail(accessError);

        if (attemptData.TotalQuestions == 0 || attemptData.CurrentQuestion is null)
            return RequestResponse<AttemptQuestionSnapshotDto>.Fail(
                Error.NotFound("Attempt.QuestionNotFound", "The current question for this attempt was not found."));

        var startedAtUtc = DateTime.SpecifyKind(attemptData.StartTime, DateTimeKind.Utc);
        var deadlineUtc = DateTime.SpecifyKind(attemptData.Deadline, DateTimeKind.Utc);

        return RequestResponse<AttemptQuestionSnapshotDto>.OK(new AttemptQuestionSnapshotDto(
            AttemptId: attemptData.Id,
            QuizId: attemptData.QuizId,
            QuizTitle: attemptData.QuizTitleSnapshot,
            StartedAt: startedAtUtc,
            Deadline: deadlineUtc,
            DurationMinutes: (int)Math.Max(0, Math.Round((deadlineUtc - startedAtUtc).TotalMinutes)),
            ServerTime: serverTime,
            TotalQuestions: attemptData.TotalQuestions,
            AnsweredQuestionsCount: attemptData.AnsweredQuestionsCount,
            CurrentQuestionNumber: attemptData.CurrentQuestionIndex + 1,
            CurrentQuestion: new AttemptQuestionItemDto(
                attemptData.CurrentQuestion.QuestionId,
                attemptData.CurrentQuestion.Text),
            Options: attemptData.CurrentQuestion.Options,
            SelectedOptionId: attemptData.CurrentQuestion.SelectedOptionId,
            HasNextQuestion: attemptData.CurrentQuestionIndex < attemptData.TotalQuestions - 1,
            HasPreviousQuestion: attemptData.CurrentQuestionIndex > 0,
            NavigationRevision: attemptData.NavigationVersion,
            AnswerRevision: attemptData.CurrentQuestion.AnswerRevision
        ));
    }
}
