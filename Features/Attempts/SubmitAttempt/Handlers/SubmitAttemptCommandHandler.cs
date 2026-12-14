using exam_system.Common.Audit;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.SubmitAttempt.Commands;
using exam_system.Features.Attempts.SubmitAttempt.DTOs;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.SubmitAttempt.Handlers;

public class SubmitAttemptCommandHandler : IRequestHandler<SubmitAttemptCommand, RequestResponse<AttemptSubmissionCommandResultDto>>
{
    private readonly IGenericRepository<QuizAttempt> _attemptRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SubmitAttemptCommandHandler(IGenericRepository<QuizAttempt> attemptRepository, IUnitOfWork unitOfWork)
    {
        _attemptRepository = attemptRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse<AttemptSubmissionCommandResultDto>> Handle( SubmitAttemptCommand request, CancellationToken cancellationToken)
    {
        var utcNow = DateTime.UtcNow;

        var attempt = await _attemptRepository.GetAllAsNoTracking()
            .Where(a => a.Id == request.AttemptId)
            .Select(a => new
            {
                a.Id,
                a.StudentId,
                a.Status,
                a.Deadline,
                a.PassScoreSnapshot,
                TotalQuestions = a.AttemptQuestions.Count
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (attempt is null)
        {
            return RequestResponse<AttemptSubmissionCommandResultDto>.Fail(
                Error.NotFound("Attempt.NotFound", $"Attempt with id '{request.AttemptId}' was not found."));
        }

        if (request.ActingStudentId.HasValue && attempt.StudentId != request.ActingStudentId.Value)
        {
            return RequestResponse<AttemptSubmissionCommandResultDto>.Fail(
                Error.Forbidden("Attempt.Forbidden", "This attempt belongs to another student."));
        }

        switch (attempt.Status)
        {
            case AttemptStatus.Submitted:
            case AttemptStatus.TimedOut:
                return RequestResponse<AttemptSubmissionCommandResultDto>.OK(
                    new AttemptSubmissionCommandResultDto(AttemptSubmissionOutcome.AlreadyFinalized));

            case AttemptStatus.Cancelled:
                return RequestResponse<AttemptSubmissionCommandResultDto>.Fail(
                    Error.Conflict("Attempt.Cancelled", "A cancelled attempt cannot be submitted."));

            case AttemptStatus.InProgress:
                break;

            default:
                return RequestResponse<AttemptSubmissionCommandResultDto>.Fail(
                    Error.Conflict("Attempt.InvalidStatus",
                        $"Attempt with id '{request.AttemptId}' cannot be submitted from status '{attempt.Status}'."));
        }

        if (attempt.TotalQuestions == 0)
        {
            return RequestResponse<AttemptSubmissionCommandResultDto>.Fail(
                Error.Conflict("Attempt.NoQuestions",
                    $"Attempt with id '{request.AttemptId}' has no questions to grade."));
        }

        var timedOut = utcNow >= attempt.Deadline;

        if (!request.ActingStudentId.HasValue && !timedOut)
        {
            return RequestResponse<AttemptSubmissionCommandResultDto>.Fail(
                Error.Conflict("Attempt.NotDue", $"Attempt with id '{request.AttemptId}' is not due yet."));
        }

        var finalStatus = timedOut ? AttemptStatus.TimedOut : AttemptStatus.Submitted;
        var submittedAt = timedOut ? attempt.Deadline : utcNow;
        var auditActor = request.ActingStudentId?.ToString() ?? AuditActors.System;

        var ownsTransaction = !_unitOfWork.HasActiveTransaction;

        if (ownsTransaction)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
        }

        try
        {
            var claimQuery = _attemptRepository.GetAll()
                .Where(a => a.Id == request.AttemptId && a.Status == AttemptStatus.InProgress);

            if (!request.ActingStudentId.HasValue)
            {
                claimQuery = claimQuery.Where(a => a.Deadline <= utcNow);
            }

            var claimed = await claimQuery
                .ExecuteUpdateAsync(setters => setters
                        .SetProperty(a => a.Status, finalStatus)
                        .SetProperty(a => a.SubmittedAt, submittedAt)
                        .SetProperty(a => a.UpdatedAt, utcNow)
                        .SetProperty(a => a.UpdatedBy, auditActor),
                    cancellationToken);

            if (claimed == 0)
            {
                if (ownsTransaction)
                {
                    await _unitOfWork.RollbackAsync(cancellationToken);
                }

                return RequestResponse<AttemptSubmissionCommandResultDto>.OK(
                    new AttemptSubmissionCommandResultDto(AttemptSubmissionOutcome.AlreadyFinalized));
            }

            var totals = await _attemptRepository.GetAllAsNoTracking()
                .Where(a => a.Id == request.AttemptId)
                .Select(a => new
                {
                    TotalQuestions = a.AttemptQuestions.Count,
                    CorrectAnswers = a.AttemptQuestions.Count(aq =>
                        aq.Answer != null
                        && aq.AttemptQuestionChoices.Any(c =>
                            c.IsCorrect && c.ChoiceId == aq.Answer.SelectedChoiceId))
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (totals is null || totals.TotalQuestions == 0)
            {
                if (ownsTransaction)
                {
                    await _unitOfWork.RollbackAsync(cancellationToken);
                }

                return RequestResponse<AttemptSubmissionCommandResultDto>.Fail(
                    Error.Conflict("Attempt.NoQuestions",
                        $"Attempt with id '{request.AttemptId}' has no questions to grade."));
            }

            var score = Math.Round(100m * totals.CorrectAnswers / totals.TotalQuestions, 2);
            var passed = score >= attempt.PassScoreSnapshot;

            await _attemptRepository.GetAll()
                .Where(a => a.Id == request.AttemptId)
                .ExecuteUpdateAsync(setters => setters
                        .SetProperty(a => a.Score, score)
                        .SetProperty(a => a.Passed, passed)
                        .SetProperty(a => a.UpdatedAt, utcNow)
                        .SetProperty(a => a.UpdatedBy, auditActor),
                    cancellationToken);

            if (ownsTransaction)
            {
                await _unitOfWork.CommitAsync(cancellationToken);
            }

            return RequestResponse<AttemptSubmissionCommandResultDto>.OK(
                new AttemptSubmissionCommandResultDto(timedOut ? AttemptSubmissionOutcome.TimedOut : AttemptSubmissionOutcome.Submitted));
        }
        catch
        {
            if (ownsTransaction && _unitOfWork.HasActiveTransaction)
            {
                await _unitOfWork.RollbackAsync(cancellationToken);
            }

            throw;
        }
    }
}
