using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Enums;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Handlers;

public sealed class UnpublishQuizCommandHandler : IRequestHandler<UnpublishQuizCommand, RequestResponse<QuizUnpublishOutcome>>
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

    public async Task<RequestResponse<QuizUnpublishOutcome>> Handle(UnpublishQuizCommand request, CancellationToken cancellationToken)
    {
        var quiz = await _quizRepository.GetAll()
            .FirstOrDefaultAsync(q => q.Id == request.QuizId && !q.Diploma.IsDeleted, cancellationToken);

        if (quiz is null)
        {
            return RequestResponse<QuizUnpublishOutcome>.Fail(
                Error.NotFound("Quiz.NotFound", $"Quiz with id '{request.QuizId}' was not found."));
        }

        if (quiz.Status == QuizStatus.Draft)
        {
            return RequestResponse<QuizUnpublishOutcome>.OK(QuizUnpublishOutcome.AlreadyDraft);
        }

        if (quiz.Status != QuizStatus.Published)
        {
            return RequestResponse<QuizUnpublishOutcome>.Fail(
                Error.Conflict("Quiz.InvalidStatus", $"Quiz with id '{request.QuizId}' cannot be unpublished from status '{quiz.Status}'."));
        }

        quiz.Status = QuizStatus.Draft;
        quiz.PublishedAt = null;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return RequestResponse<QuizUnpublishOutcome>.OK(QuizUnpublishOutcome.Unpublished);
    }
}
