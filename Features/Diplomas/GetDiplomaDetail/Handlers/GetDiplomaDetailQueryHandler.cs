using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Diplomas.GetDiplomaDetail.common;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Diplomas.GetDiplomaDetail.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Handlers
{
    public class GetDiplomaDetailQueryHandler : IRequestHandler<GetDiplomaDetailQuery, RequestResponse<DiplomaDetailDto>>
    {
        private readonly IGenericRepository<Diploma> _repository;
        private readonly ICurrentUserService _currentUser;

        public GetDiplomaDetailQueryHandler(IGenericRepository<Diploma> repository, ICurrentUserService currentUser)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public async Task<RequestResponse<DiplomaDetailDto>> Handle(GetDiplomaDetailQuery request, CancellationToken cancellationToken)
        {
            if(!Guid.TryParse(_currentUser.UserId, out var studentId) || studentId == Guid.Empty)
                return RequestResponse<DiplomaDetailDto>.Fail(Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

            var now = DateTime.UtcNow;
            var finalized = new[] { AttemptStatus.Submitted, AttemptStatus.TimedOut };

            var diploma = await _repository.GetAllAsNoTracking()
                .Where(d => d.Id == request.DiplomaId
                            && d.Quizzes.Any(q => q.Status == QuizStatus.Published && !q.IsDeleted))
                .Select(d => new
                {
                    d.Id,
                    d.Title,
                    d.Description,
                    IsEnrolled = d.Enrollments.Any(e => e.StudentId == studentId && !e.IsDeleted),
                    Quizzes = d.Quizzes.Where(q => q.Status == QuizStatus.Published && !q.IsDeleted)
                                        .OrderBy(q => q.StartDate).ThenBy(q => q.Title).ThenBy(q => q.Id)
                                        .Select(q => new
                                        {
                                            q.Id,
                                            q.Title,
                                            q.Instructions,
                                            q.StartDate,
                                            q.EndDate,
                                            q.DurationMinutes,
                                            q.PassScore,
                                            q.MaxAttempts,
                                            QuestionCount = q.QuizQuestions.Count(x => !x.IsDeleted),
                                            BestScore = q.Attempts.Where(a => a.StudentId == studentId && finalized.Contains(a.Status))
                                                                  .Max(a => (decimal?)a.Score),
                                            FinalizedAttempts = q.Attempts.Count(a => a.StudentId == studentId && finalized.Contains(a.Status)),
                                            ActiveAttemptsCount = q.Attempts.Count(a => a.Status == AttemptStatus.InProgress)
                                        }).ToList()
                }).FirstOrDefaultAsync(cancellationToken);

            if (diploma is null)
                return RequestResponse<DiplomaDetailDto>.Fail(Error.NotFound("Diploma.NotFound", "Diploma Doesn't exist or is hidden"));

            var active = request.ActiveAttempt;
            var live = active is not null && active.Deadline > now;
            var overdue = active is not null && active.Deadline <= now; // in-progress but past deadline, so cannot resume

            var quizzes = diploma.Quizzes.Select(q =>
            {
                var availability = QuizAvailabilityRules.Derive(q.StartDate, q.EndDate, q.ActiveAttemptsCount, now);
                var remaining = QuizAvailabilityRules.RemainingAttempts(q.MaxAttempts, q.FinalizedAttempts);
                
                var resumable = live && active!.QuizId == q.Id;
                var otherActive = live && active!.QuizId != q.Id;
                var blockReason = resumable ? null : QuizAvailabilityRules.GetStartBlockReason(availability,
                    diploma.IsEnrolled, remaining, otherActive, overdue);
                return new QuizSummaryDto
                {
                    Id = q.Id,
                    Title = q.Title,
                    Instructions = q.Instructions,
                    QuestionCount = q.QuestionCount,
                    StartDate = q.StartDate,
                    EndDate = q.EndDate,
                    DurationInMinutes = q.DurationMinutes,
                    PassScore = q.PassScore,
                    BestScore = q.BestScore,
                    RemainingAttempts = remaining,
                    Availability = availability,
                    CanStart = !resumable && blockReason is null,
                    StartBlockReason = blockReason,
                    CanResume = resumable,
                    ActiveAttemptId = resumable ? request.ActiveAttempt!.AttemptId : null,
                };

            }).ToList();

            return RequestResponse<DiplomaDetailDto>.OK(new DiplomaDetailDto
            {
                Id = diploma.Id,
                Title = diploma.Title,
                Description = diploma.Description,
                IsEnrolled = diploma.IsEnrolled,
                Quizzes = quizzes
            });
        }
    }
}
