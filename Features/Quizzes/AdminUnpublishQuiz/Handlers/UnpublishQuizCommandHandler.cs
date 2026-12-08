using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.DTOs;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Handlers;

public sealed class UnpublishQuizCommandHandler : IRequestHandler<UnpublishQuizCommand, RequestResponse<UnpublishQuizResultDto>>
{
    private readonly IGenericRepository<Quiz> _quizRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UnpublishQuizCommandHandler(
        IGenericRepository<Quiz> quizRepository,
        IUnitOfWork unitOfWork)
    {
        _quizRepository = quizRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse<UnpublishQuizResultDto>> Handle(UnpublishQuizCommand request, CancellationToken cancellationToken)
    {
        var quiz = await _quizRepository.GetAll().Where(q => q.Id == request.QuizId && !q.Diploma.IsDeleted)
        .Select(q => new Quiz
        {
            Id = q.Id,
            Status = q.Status,
            PublishedAt = q.PublishedAt
        }).FirstOrDefaultAsync(cancellationToken);

        if (quiz is null)
        {
            return RequestResponse<UnpublishQuizResultDto>.Fail(
                Error.NotFound("Quiz.NotFound", $"Quiz with id '{request.QuizId}' was not found."));
        }

        if (quiz.Status == QuizStatus.Draft)
        {
            return RequestResponse<UnpublishQuizResultDto>.OK(new UnpublishQuizResultDto(
                QuizId: quiz.Id,
                Status: quiz.Status,
                PublishedAt: quiz.PublishedAt,
                AlreadyDraft: true));
        }

        if (quiz.Status != QuizStatus.Published)
        {
            return RequestResponse<UnpublishQuizResultDto>.Fail(
                Error.Conflict("Quiz.InvalidStatus", $"Quiz with id '{request.QuizId}' cannot be unpublished from status '{quiz.Status}'."));
        }

        quiz.Status = QuizStatus.Draft;
        quiz.PublishedAt = null;
        _quizRepository.SaveInclude(quiz, nameof(Quiz.Status), nameof(Quiz.PublishedAt));
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return RequestResponse<UnpublishQuizResultDto>.OK(new UnpublishQuizResultDto(
            QuizId: quiz.Id,
            Status: quiz.Status,
            PublishedAt: quiz.PublishedAt,
            AlreadyDraft: false));
    }
}
