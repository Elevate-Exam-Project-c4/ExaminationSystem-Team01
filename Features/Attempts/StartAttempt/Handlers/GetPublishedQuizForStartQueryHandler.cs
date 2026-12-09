using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers;

public sealed class GetPublishedQuizForStartQueryHandler : IRequestHandler<GetPublishedQuizForStartQuery, RequestResponse<PublishedQuizForStartDto>>
{
    private readonly IGenericRepository<Quiz> _quizRepository;

    public GetPublishedQuizForStartQueryHandler(IGenericRepository<Quiz> quizRepository)
    {
        _quizRepository = quizRepository;
    }

    public async Task<RequestResponse<PublishedQuizForStartDto>> Handle(GetPublishedQuizForStartQuery request, CancellationToken cancellationToken)
    {
        var quiz = await _quizRepository.GetAllAsNoTracking()
            .Where(q => q.Id == request.QuizId
                        && q.Status == QuizStatus.Published
                        && !q.Diploma.IsDeleted)
            .Select(q => new PublishedQuizForStartDto(
                q.Id,
                q.DiplomaId,
                q.Title,
                q.StartDate,
                q.EndDate,
                q.DurationMinutes,
                q.PassScore,
                q.MaxAttempts))
            .FirstOrDefaultAsync(cancellationToken);

        if (quiz is null)
        {
            return RequestResponse<PublishedQuizForStartDto>.Fail(
                Error.NotFound("Quiz.NotFound", $"Quiz with id '{request.QuizId}' was not found."));
        }

        return RequestResponse<PublishedQuizForStartDto>.OK(quiz);
    }
}
