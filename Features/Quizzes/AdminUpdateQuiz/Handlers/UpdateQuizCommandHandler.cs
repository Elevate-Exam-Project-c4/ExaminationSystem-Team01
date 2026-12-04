using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using exam_system.Features.Quizzes.AdminUpdateQuiz.DTOs;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Handlers;

public class UpdateQuizCommandHandler: IRequestHandler<UpdateQuizCommand, RequestResponse<bool>>
{
    private readonly IGenericRepository<Quiz> _quizRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateQuizCommandHandler(IUnitOfWork unitOfWork, IGenericRepository<Quiz> quizRepository)
    {
        _unitOfWork = unitOfWork;
        _quizRepository = quizRepository;
    }

    public async Task<RequestResponse<bool>> Handle(UpdateQuizCommand request, CancellationToken cancellationToken)
    {
        Quiz? quiz = await _quizRepository.GetByIdAsync(request.QuizId, cancellationToken);

        if (quiz is null)
            return RequestResponse<bool>.Fail(
                Error.NotFound("Quiz.NotFound", $"Quiz with id '{request.QuizId}' was not found."));

        var dto = request.Request;
        quiz.Title = dto.Title.Trim();
        quiz.Instructions = dto.Instructions;

        if (request.IsSettingsLocked)
        {
            _quizRepository.SaveInclude(quiz, nameof(Quiz.Title), nameof(Quiz.Instructions));
        }
        else
        {
            quiz.StartDate = QuizSettingsValidatorExtensions.NormalizeToUtc(dto.StartDate);
            quiz.EndDate = QuizSettingsValidatorExtensions.NormalizeToUtc(dto.EndDate);
            quiz.DurationMinutes = dto.DurationMinutes;
            quiz.PassScore = dto.PassScore;
            quiz.MaxAttempts = dto.MaxAttempts;

            _quizRepository.SaveInclude(quiz, nameof(Quiz.Title), nameof(Quiz.Instructions), nameof(Quiz.StartDate),
                nameof(Quiz.EndDate), nameof(Quiz.DurationMinutes), nameof(Quiz.PassScore), nameof(Quiz.MaxAttempts));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return RequestResponse<bool>.OK(request.IsSettingsLocked);
    }
}
