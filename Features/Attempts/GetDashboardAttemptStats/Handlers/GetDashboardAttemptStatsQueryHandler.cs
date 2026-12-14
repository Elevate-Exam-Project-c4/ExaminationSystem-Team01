using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.GetDashboardAttemptStats.DTOs;
using exam_system.Features.Attempts.GetDashboardAttemptStats.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.GetDashboardAttemptStats.Handlers
{
    public class GetDashboardAttemptStatsQueryHandler : IRequestHandler<GetDashboardAttemptStatsQuery, RequestResponse<AttemptStatsDto>>
    {
        private readonly IGenericRepository<QuizAttempt> _repository;
        private readonly ICurrentUserService _currentUser;

        public GetDashboardAttemptStatsQueryHandler(IGenericRepository<QuizAttempt> repository, ICurrentUserService currentUser)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public async Task<RequestResponse<AttemptStatsDto>> Handle(GetDashboardAttemptStatsQuery request, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(_currentUser.UserId, out var studentId) || studentId == Guid.Empty)
                return RequestResponse<AttemptStatsDto>.Fail(Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

            var finalized = new[] { AttemptStatus.Submitted, AttemptStatus.TimedOut };

            var attempts = _repository.GetAllAsNoTracking().Where(a => a.StudentId == studentId);

            // One aggregate query over finalized attempts. A student with none gets no row (-> zeros below).
            // Time spent = StartTime to the end of the attempt, never later than its Deadline.
            var totals = await attempts
                .Where(a => finalized.Contains(a.Status))
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    Count = g.Count(),
                    Passed = g.Count(a => a.Passed == true),
                    Average = g.Average(a => (decimal?)a.Score),
                    Seconds = g.Sum(a => (long)EF.Functions.DateDiffSecond(
                        a.StartTime,
                        a.SubmittedAt == null || a.SubmittedAt > a.Deadline ? a.Deadline : a.SubmittedAt.Value))
                })
                .FirstOrDefaultAsync(cancellationToken);

            var recent = await attempts
                .OrderByDescending(a => a.StartTime).ThenByDescending(a => a.Id)
                .Take(5)  // the latest 5 attempts
                .Select(a => new RecentAttemptDto
                {
                    AttemptId = a.Id,
                    QuizId = a.QuizId,
                    QuizTitle = a.QuizTitleSnapshot,
                    Status = a.Status,
                    Score = a.Score,
                    Passed = a.Passed,
                    StartTime = a.StartTime,
                    SubmittedAt = a.SubmittedAt
                })
                .ToListAsync(cancellationToken);

            var count = totals?.Count ?? 0;
            var passed = totals?.Passed ?? 0;

            return RequestResponse<AttemptStatsDto>.OK(new AttemptStatsDto
            {
                FinalizedAttemptsCount = count,
                PassedAttemptsCount = passed,
                AverageScore = Math.Round(totals?.Average ?? 0m, 2),
                PassRate = count == 0 ? 0m : Math.Round(100m * passed / count, 2),
                TimeSpentSeconds = totals?.Seconds ?? 0L,
                RecentAttempts = recent
            });
        }
    }
}
