using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminPublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminPublishQuiz.DTOs;
using exam_system.Features.Quizzes.AdminPublishQuiz.Enums;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Handlers;

public sealed class PublishQuizCommandHandler : IRequestHandler<PublishQuizCommand, RequestResponse<PublishQuizCommandResultDto>>
{
    private readonly IGenericRepository<Quiz> _quizRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PublishQuizCommandHandler(IGenericRepository<Quiz> quizRepository, IUnitOfWork unitOfWork)
    {
        _quizRepository = quizRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse<PublishQuizCommandResultDto>> Handle(PublishQuizCommand request, CancellationToken cancellationToken)
    {
        bool startedTransaction = false;
        if (!_unitOfWork.HasActiveTransaction)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            startedTransaction = true;
        }

        try
        {
            var quiz = await _quizRepository.GetAll()
                .FirstOrDefaultAsync(q => q.Id == request.QuizId && !q.Diploma.IsDeleted, cancellationToken);

            if (quiz is null)
            {
                if (startedTransaction)
                    await _unitOfWork.RollbackAsync(CancellationToken.None);

                return RequestResponse<PublishQuizCommandResultDto>.Fail(
                    Error.NotFound("Quiz.NotFound", $"Quiz with id '{request.QuizId}' was not found."));
            }

            if (quiz.Status == QuizStatus.Archived)
            {
                if (startedTransaction)
                    await _unitOfWork.RollbackAsync(CancellationToken.None);

                return RequestResponse<PublishQuizCommandResultDto>.Fail(
                    Error.Conflict("Quiz.Archived", "An archived quiz cannot be published."));
            }

            if (quiz.Status == QuizStatus.Published)
            {
                if (startedTransaction)
                    await _unitOfWork.CommitAsync(cancellationToken);

                return RequestResponse<PublishQuizCommandResultDto>.OK(
                    new PublishQuizCommandResultDto(QuizPublishOutcome.AlreadyPublished, quiz.PublishedAt));
            }

            if (quiz.Status != QuizStatus.Draft)
            {
                if (startedTransaction)
                    await _unitOfWork.RollbackAsync(CancellationToken.None);

                return RequestResponse<PublishQuizCommandResultDto>.Fail(
                    Error.Conflict("Quiz.InvalidStatus", $"Quiz with id '{request.QuizId}' cannot be published from status '{quiz.Status}'."));
            }

            quiz.Status = QuizStatus.Published;
            quiz.PublishedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (startedTransaction)
                await _unitOfWork.CommitAsync(cancellationToken);

            return RequestResponse<PublishQuizCommandResultDto>.OK(
                new PublishQuizCommandResultDto(QuizPublishOutcome.Published, quiz.PublishedAt));
        }
        catch
        {
            if (startedTransaction && _unitOfWork.HasActiveTransaction)
                await _unitOfWork.RollbackAsync(CancellationToken.None);

            throw;
        }
    }
}

