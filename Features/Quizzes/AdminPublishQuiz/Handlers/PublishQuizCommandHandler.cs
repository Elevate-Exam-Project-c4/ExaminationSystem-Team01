using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminPublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminPublishQuiz.DTOs;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Handlers;

public sealed class PublishQuizCommandHandler : IRequestHandler<PublishQuizCommand, RequestResponse<PublishQuizResultDto>>
{
    private readonly IGenericRepository<Quiz> _quizRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PublishQuizCommandHandler(IGenericRepository<Quiz> quizRepository, IUnitOfWork unitOfWork)
    {
        _quizRepository = quizRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse<PublishQuizResultDto>> Handle(PublishQuizCommand request, CancellationToken cancellationToken)
    {
        bool startedTransaction = false;
        if (!_unitOfWork.HasActiveTransaction)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            startedTransaction = true;
        }

        try
        {
            var quiz = await _quizRepository.GetAllAsNoTracking().FirstOrDefaultAsync(q => q.Id == request.QuizId && !q.Diploma.IsDeleted, cancellationToken);

            if (quiz is null)
            {
                if (startedTransaction)
                    await _unitOfWork.RollbackAsync(cancellationToken);

                return RequestResponse<PublishQuizResultDto>.Fail(Error.NotFound("Quiz.NotFound", $"Quiz with id '{request.QuizId}' was not found."));
            }

            if (quiz.Status == QuizStatus.Archived)
            {
                if (startedTransaction)
                    await _unitOfWork.RollbackAsync(cancellationToken);

                return RequestResponse<PublishQuizResultDto>.Fail(Error.Conflict("Quiz.Archived", "An archived quiz cannot be published."));
            }

            bool hasInProgressAttempts = quiz.Attempts.Any(a => a.Status == AttemptStatus.InProgress);

            var utcNow = DateTime.UtcNow;
            var availability = QuizAvailabilityHelper.Compute(quiz.Status, quiz.StartDate, quiz.EndDate, hasInProgressAttempts, utcNow);

            if (quiz.Status == QuizStatus.Published)
            {
                if (startedTransaction)
                    await _unitOfWork.CommitAsync(cancellationToken);

                return RequestResponse<PublishQuizResultDto>.OK(new PublishQuizResultDto(
                    QuizId: quiz.Id,
                    Status: quiz.Status,
                    Availability: availability,
                    PublishedAt: quiz.PublishedAt,
                    AlreadyPublished: true));
            }

            quiz.Status = QuizStatus.Published;
            quiz.PublishedAt = utcNow;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (startedTransaction)
                await _unitOfWork.CommitAsync(cancellationToken);

            return RequestResponse<PublishQuizResultDto>.OK(new PublishQuizResultDto(
                QuizId: quiz.Id,
                Status: quiz.Status,
                Availability: availability,
                PublishedAt: DateTime.SpecifyKind(quiz.PublishedAt.Value, DateTimeKind.Utc),
                AlreadyPublished: false));
        }
        catch
        {
            if (startedTransaction && _unitOfWork.HasActiveTransaction)
                await _unitOfWork.RollbackAsync(cancellationToken);

            throw;
        }
    }
}

