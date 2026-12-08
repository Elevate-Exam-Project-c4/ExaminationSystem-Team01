using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Handlers;

public class UpdateQuizCommandHandler: IRequestHandler<UpdateQuizCommand, RequestResponse>
{
    private readonly IGenericRepository<Quiz> _quizRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateQuizCommandHandler(IUnitOfWork unitOfWork, IGenericRepository<Quiz> quizRepository)
    {
        _unitOfWork = unitOfWork;
        _quizRepository = quizRepository;
    }

    public async Task<RequestResponse> Handle(UpdateQuizCommand request, CancellationToken cancellationToken)
    {
        Quiz? quiz = await _quizRepository.GetAll().Where(q => q.Id == request.QuizId && !q.Diploma.IsDeleted).FirstOrDefaultAsync(cancellationToken);

        if (quiz is null)
            return RequestResponse.Fail(
                Error.NotFound("Quiz.NotFound", $"Quiz with id '{request.QuizId}' was not found."));

        var dto = request.Request;
        var normalizedStartDate = QuizSettingsValidatorExtensions.NormalizeToUtc(dto.StartDate);
        var normalizedEndDate = QuizSettingsValidatorExtensions.NormalizeToUtc(dto.EndDate);
        var effectivePassScore = dto.PassScore ?? QuizSettingsValidatorExtensions.DefaultPassScore;

        if (quiz.Status == QuizStatus.Published && quiz.EndDate <= DateTime.UtcNow
            && (quiz.StartDate != normalizedStartDate || quiz.EndDate != normalizedEndDate))
        {
            return RequestResponse.Fail(
                Error.Conflict("Quiz.EntryClosed", "A closed quiz cannot be rescheduled."));
        }

        var settingsChanged = quiz.DurationMinutes != dto.DurationMinutes
            || quiz.PassScore != effectivePassScore
            || quiz.MaxAttempts != dto.MaxAttempts
            || quiz.StartDate != normalizedStartDate
            || quiz.EndDate != normalizedEndDate;

        if (settingsChanged)
        {
            var isSettingsLocked = await _quizRepository.GetAll().IgnoreQueryFilters()
                .Where(q => q.Id == quiz.Id && !q.IsDeleted && !q.Diploma.IsDeleted)
                .AnyAsync(q => q.Attempts.Any(), cancellationToken);

            if (isSettingsLocked)
            {
                return RequestResponse.Fail(
                    Error.Conflict("Quiz.SettingsLocked", "Assessment settings cannot be changed after the first attempt."));
            }
        }

        quiz.Title = dto.Title.Trim();
        quiz.Instructions = dto.Instructions?.Trim();
        quiz.StartDate = normalizedStartDate;
        quiz.EndDate = normalizedEndDate;
        quiz.DurationMinutes = dto.DurationMinutes;
        quiz.PassScore = effectivePassScore;
        quiz.MaxAttempts = dto.MaxAttempts;

        _quizRepository.SaveInclude(quiz, nameof(Quiz.Title), nameof(Quiz.Instructions), nameof(Quiz.StartDate),
            nameof(Quiz.EndDate), nameof(Quiz.DurationMinutes), nameof(Quiz.PassScore), nameof(Quiz.MaxAttempts));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return RequestResponse.OK();
    }
}
