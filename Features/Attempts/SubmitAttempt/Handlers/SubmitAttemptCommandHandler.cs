using exam_system.Common.Audit;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.SubmitAttempt.Commands;
using exam_system.Features.Attempts.SubmitAttempt.DTOs;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.SubmitAttempt.Handlers
{
    public class SubmitAttemptCommandHandler : IRequestHandler<SubmitAttemptCommand, RequestResponse<AttemptSubmissionCommandResultDto>>
    {
        private readonly IGenericRepository<QuizAttempt> _attemptRepository;

        public SubmitAttemptCommandHandler(IGenericRepository<QuizAttempt> attemptRepository)
        {
            _attemptRepository = attemptRepository;
        }

        public async Task<RequestResponse<AttemptSubmissionCommandResultDto>> Handle(
            SubmitAttemptCommand request, CancellationToken cancellationToken)
        {

            var attempt = await _attemptRepository.GetAllAsNoTracking()
                .Where(a => a.Id == request.AttemptId)
                .Select(a => new
                {
                    a.Id,
                    a.StudentId,
                    a.Status,
                    a.Deadline,
                    a.PassScoreSnapshot,
                    TotalQuestions = a.AttemptQuestions.Count,
                    AnsweredQuestions = a.AttemptQuestions.Count(aq =>
                        aq.Answer != null && aq.Answer.SelectedChoiceId != null),
                    CorrectAnswers = a.AttemptQuestions.Count(aq =>
                        aq.Answer != null
                        && aq.AttemptQuestionChoices.Any(c => c.IsCorrect && c.ChoiceId == aq.Answer.SelectedChoiceId))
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
                // Already closed: report it as such. The caller reads the saved outcome; nothing is graded again.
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


            var score = Math.Round(100m * attempt.CorrectAnswers / attempt.TotalQuestions, 2);
            var passed = score >= attempt.PassScoreSnapshot;

            var utcNow = DateTime.UtcNow;

            var timedOut = utcNow >= attempt.Deadline;
            var finalStatus = timedOut ? AttemptStatus.TimedOut : AttemptStatus.Submitted;
            var submittedAt = timedOut ? attempt.Deadline : utcNow;

            var auditActor = request.ActingStudentId?.ToString() ?? AuditActors.System;


            var updated = await _attemptRepository.GetAll()
                .Where(a => a.Id == request.AttemptId && a.Status == AttemptStatus.InProgress)
                .ExecuteUpdateAsync(setters => setters
                        .SetProperty(a => a.Status, finalStatus)
                        .SetProperty(a => a.Score, score)
                        .SetProperty(a => a.Passed, passed)
                        .SetProperty(a => a.SubmittedAt, submittedAt)
                        .SetProperty(a => a.UpdatedAt, utcNow)
                        .SetProperty(a => a.UpdatedBy, auditActor),
                    cancellationToken);

            if (updated == 0)
            {
                return RequestResponse<AttemptSubmissionCommandResultDto>.OK(
                    new AttemptSubmissionCommandResultDto(AttemptSubmissionOutcome.AlreadyFinalized));
            }

            return RequestResponse<AttemptSubmissionCommandResultDto>.OK(
                new AttemptSubmissionCommandResultDto(
                    timedOut ? AttemptSubmissionOutcome.TimedOut : AttemptSubmissionOutcome.Submitted));
        }

    }
}
