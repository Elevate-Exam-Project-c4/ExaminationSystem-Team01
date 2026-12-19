using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.GetAttemptHistory.DTOs;
using exam_system.Features.Attempts.GetAttemptHistory.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.GetAttemptHistory.Handlers
{
    public class GetAttemptHistoryQueryHandler : IRequestHandler<GetAttemptHistoryQuery, RequestResponse<PaginatedResult<AttemptHistoryItemDto>>>
    {
        private readonly IGenericRepository<QuizAttempt> _repository;
        private readonly ICurrentUserService _currentUser;

        public GetAttemptHistoryQueryHandler(IGenericRepository<QuizAttempt> repository, ICurrentUserService currentUser)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public async Task<RequestResponse<PaginatedResult<AttemptHistoryItemDto>>> Handle(GetAttemptHistoryQuery request, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(_currentUser.UserId, out var studentId) || studentId == Guid.Empty)
                return RequestResponse<PaginatedResult<AttemptHistoryItemDto>>.Fail(Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

            var now = DateTime.UtcNow;
            var finalized = new[] { AttemptStatus.Submitted, AttemptStatus.TimedOut };

            // IgnoreQueryFilters: history must include retired content. Reading a.Quiz joins the FILTERED quiz set, so a
            // soft-deleted quiz would otherwise make its attempts disappear. That also switches off the attempt's own
            // soft-delete filter, hence the explicit !IsDeleted checks (here and inside the subqueries).
            var page = await _repository.GetAllAsNoTracking()
                .IgnoreQueryFilters()
                .Where(a => a.StudentId == studentId && !a.IsDeleted)
                .OrderByDescending(a => a.StartTime).ThenByDescending(a => a.Id)     // newest first, stable for paging
                .Select(a => new AttemptHistoryItemDto
                {
                    AttemptId = a.Id,
                    QuizId = a.QuizId,
                    QuizTitle = a.QuizTitleSnapshot,
                    Status = a.Status,

                    // Null for an active attempt, even if a stale value were ever stored.
                    Score = a.Status == AttemptStatus.InProgress ? (decimal?)null : a.Score,
                    Passed = a.Status == AttemptStatus.InProgress ? (bool?)null : a.Passed,
                    SubmittedAt = a.Status == AttemptStatus.InProgress ? (DateTime?)null : a.SubmittedAt,

                    StartTime = a.StartTime,
                    Deadline = a.Deadline,
                    CanResume = a.Status == AttemptStatus.InProgress && a.Deadline > now,

                    QuizBestScore = a.Quiz.Attempts
                        .Where(x => x.StudentId == studentId && !x.IsDeleted && finalized.Contains(x.Status))
                        .Max(x => (decimal?)x.Score),

                    ReviewReleaseAt = a.Quiz.EndDate.AddMinutes(a.Quiz.DurationMinutes),
                    IsReviewAvailable = finalized.Contains(a.Status)
                        && now >= a.Quiz.EndDate.AddMinutes(a.Quiz.DurationMinutes)
                        && !a.Quiz.Attempts.Any(x => x.Status == AttemptStatus.InProgress && !x.IsDeleted)
                })
                .ToPagedResultAsync(request.Pagination, cancellationToken);

            return RequestResponse<PaginatedResult<AttemptHistoryItemDto>>.OK(page);   // empty history = 200 with no items
        }
    }
}
