using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Handlers;

public sealed class UnpublishQuizCommandHandler : IRequestHandler<UnpublishQuizCommand, RequestResponse<bool>>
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

    public async Task<RequestResponse<bool>> Handle(UnpublishQuizCommand request, CancellationToken cancellationToken)
    {
        var quiz = await _quizRepository.GetAll()
            .Where(q => q.Id == request.QuizId && !q.Diploma.IsDeleted)
            .FirstOrDefaultAsync(cancellationToken);

        if (quiz is null)
        {
            return RequestResponse<bool>.Fail(
                Error.NotFound("Quiz.NotFound", $"Quiz with id '{request.QuizId}' was not found."));
        }

        if (quiz.Status == QuizStatus.Draft)
        {
            return RequestResponse<bool>.OK(false);
        }

        if (quiz.Status != QuizStatus.Published)
        {
            return RequestResponse<bool>.Fail(
                Error.Conflict("Quiz.InvalidStatus",
                    $"Quiz with id '{request.QuizId}' cannot be unpublished from status '{quiz.Status}'."));
        }

        quiz.Status = QuizStatus.Draft;
        quiz.PublishedAt = null;
        _quizRepository.SaveInclude(quiz, nameof(Quiz.Status), nameof(Quiz.PublishedAt));
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return RequestResponse<bool>.OK(true);
    }
}
