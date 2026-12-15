using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Features.Attempts.GetAttemptResults.DTOs;
using exam_system.Features.Attempts.GetAttemptResults.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.GetAttemptResults.Handlers
{
    public class GetAttemptReviewQueryHandler : IRequestHandler<GetAttemptReviewQuery, RequestResponse<IReadOnlyList<ReviewQuestionDto>>>
    {
        private readonly IGenericRepository<QuizAttempt> _repository;
        private readonly ICurrentUserService _currentUser;

        public GetAttemptReviewQueryHandler(IGenericRepository<QuizAttempt> repository, ICurrentUserService currentUser)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public async Task<RequestResponse<IReadOnlyList<ReviewQuestionDto>>> Handle(GetAttemptReviewQuery request, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(_currentUser.UserId, out var studentId) || studentId == Guid.Empty)
                return RequestResponse<IReadOnlyList<ReviewQuestionDto>>.Fail(Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

            var rows = await _repository.GetAllAsNoTracking()
                .Where(a => a.Id == request.AttemptId && a.StudentId == studentId)
                .SelectMany(a => a.AttemptQuestions)
                .OrderBy(q => q.OrderIndex)
                .Select(q => new
                {
                    q.QuestionId,
                    q.OrderIndex,
                    q.Text,
                    q.Explanation,
                    SelectedChoiceId = q.Answer == null ? null : q.Answer.SelectedChoiceId,
                    Choices = q.AttemptQuestionChoices
                        .OrderBy(c => c.OrderIndex)
                        .Select(c => new { c.ChoiceId, c.Text, c.IsCorrect })
                        .ToList()
                })
                .ToListAsync(cancellationToken);

            var review = rows.Select(r =>
            {
                var choices = r.Choices.Select(c => new ReviewChoiceDto
                {
                    ChoiceId = c.ChoiceId,
                    Text = c.Text,
                    IsCorrect = c.IsCorrect,
                    IsSelected = r.SelectedChoiceId == c.ChoiceId
                }).ToList();

                return new ReviewQuestionDto
                {
                    Number = r.OrderIndex + 1,
                    QuestionId = r.QuestionId,
                    Text = r.Text,
                    Explanation = r.Explanation,
                    IsAnswered = r.SelectedChoiceId is not null,
                    IsCorrect = choices.Any(c => c.IsSelected && c.IsCorrect),   // blank answers are incorrect
                    Choices = choices
                };
            }).ToList();

            return RequestResponse<IReadOnlyList<ReviewQuestionDto>>.OK(review);
        }
    }
}
