using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminPublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminPublishQuiz.DTOs;
using exam_system.Features.Quizzes.AdminPublishQuiz.Enums;
using exam_system.Features.Quizzes.AdminPublishQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminPublishQuiz.Queries;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Handlers;

public sealed class PublishQuizOrchestratorCommandHandler : IRequestHandler<PublishQuizOrchestratorCommand, RequestResponse<PublishQuizOrchestratorResultDto>>
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;

    public PublishQuizOrchestratorCommandHandler(IMediator mediator, IUnitOfWork unitOfWork)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse<PublishQuizOrchestratorResultDto>> Handle(PublishQuizOrchestratorCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        QuizPublishStateDto currentState;
        PublishQuizCommandResultDto publishCommandResult;

        try
        {
            var currentStateResult = await _mediator.Send(new GetQuizPublishStateQuery(request.QuizId), cancellationToken);
            if (!currentStateResult.Success)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
                return RequestResponse<PublishQuizOrchestratorResultDto>.Fail([.. currentStateResult.Errors]);
            }

            currentState = currentStateResult.Data;
            if (currentState.Status == QuizStatus.Archived)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
                return RequestResponse<PublishQuizOrchestratorResultDto>.Fail(
                    Error.Conflict("Quiz.Archived", "An archived quiz cannot be published."));
            }

            if (currentState.Status == QuizStatus.Published)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
                return RequestResponse<PublishQuizOrchestratorResultDto>.OK(
                    new PublishQuizOrchestratorResultDto(
                        PublishResult: new PublishQuizResultDto(
                            QuizId: currentState.QuizId,
                            Status: currentState.Status,
                            Availability: currentState.Availability,
                            PublishedAt: currentState.PublishedAt,
                            AlreadyPublished: true)));
            }

            var readiness = await _mediator.Send(new GetQuizReadinessQuery(request.QuizId), cancellationToken);
            if (!readiness.Success)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
                return RequestResponse<PublishQuizOrchestratorResultDto>.Fail([.. readiness.Errors]);
            }

            if (!readiness.Data.IsReady)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
                return RequestResponse<PublishQuizOrchestratorResultDto>.OK(
                    new PublishQuizOrchestratorResultDto(Readiness: readiness.Data));
            }

            var publishResult = await _mediator.Send(new PublishQuizCommand(request.QuizId), cancellationToken);
            if (!publishResult.Success)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
                return RequestResponse<PublishQuizOrchestratorResultDto>.Fail([.. publishResult.Errors]);
            }

            publishCommandResult = publishResult.Data;

            await _unitOfWork.CommitAsync(cancellationToken);
        }
        catch
        {
            if (_unitOfWork.HasActiveTransaction)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
            }

            throw;
        }

        DateTime? publishedAtUtc = publishCommandResult.PublishedAt.HasValue
            ? DateTime.SpecifyKind(publishCommandResult.PublishedAt.Value, DateTimeKind.Utc)
            : null;
        var availability = QuizAvailabilityHelper.Compute(QuizStatus.Published, currentState.StartDateUtc, currentState.EndDateUtc, currentState.HasInProgressAttempts, DateTime.UtcNow);

        return RequestResponse<PublishQuizOrchestratorResultDto>.OK(
            new PublishQuizOrchestratorResultDto(
                PublishResult: new PublishQuizResultDto(
                    QuizId: currentState.QuizId,
                    Status: QuizStatus.Published,
                    Availability: availability,
                    PublishedAt: publishedAtUtc,
                    AlreadyPublished: publishCommandResult.Outcome == QuizPublishOutcome.AlreadyPublished)));
    }
}
