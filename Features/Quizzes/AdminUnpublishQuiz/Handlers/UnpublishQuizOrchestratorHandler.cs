using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.DTOs;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Enums;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Handlers;

public sealed class UnpublishQuizOrchestratorHandler : IRequestHandler<UnpublishQuizOrchestratorCommand, RequestResponse<UnpublishQuizResultDto>>
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;

    public UnpublishQuizOrchestratorHandler(IMediator mediator, IUnitOfWork unitOfWork)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse<UnpublishQuizResultDto>> Handle(UnpublishQuizOrchestratorCommand request, CancellationToken cancellationToken)
    {
        //TODO:finalize expired quiz attempts
             //These are temporary lines to finalize expired quiz attempts before unpublishing the quiz.
        //var finalizeResult = await _mediator.Send(new ExampleCommand(request.QuizId, DateTime.UtcNow), cancellationToken);
        //if(!finalizeResult.Success)
        //{
        //    return RequestResponse.Fail(finalizeResult.Errors.ToArray());
        //}

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        bool alreadyDraft;

        try
        {
            // Persist the Draft transition first so SQL Server holds a row lock on the quiz before checking attempts.
            var unpublishResult = await _mediator.Send(new UnpublishQuizCommand(request.QuizId), cancellationToken);
            if (!unpublishResult.Success)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
                return RequestResponse<UnpublishQuizResultDto>.Fail([.. unpublishResult.Errors]);
            }

            alreadyDraft = unpublishResult.Data == QuizUnpublishOutcome.AlreadyDraft;

            if (alreadyDraft)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
            }
            else
            {
                var activeAttemptsResult = await _mediator.Send(new HasActiveQuizAttemptsQuery(request.QuizId), cancellationToken);
                if (!activeAttemptsResult.Success)
                {
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                    return RequestResponse<UnpublishQuizResultDto>.Fail([.. activeAttemptsResult.Errors]);
                }

                if (activeAttemptsResult.Data)
                {
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                    return RequestResponse<UnpublishQuizResultDto>.Fail(Error.Conflict("Quiz.ActiveAttempts", "Cannot unpublish quiz while one or more students have an in-progress attempt."));
                }

                await _unitOfWork.CommitAsync(cancellationToken);
            }
        }
        catch
        {
            if (_unitOfWork.HasActiveTransaction)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
            }

            throw;
        }

        return RequestResponse<UnpublishQuizResultDto>.OK(new UnpublishQuizResultDto(
            QuizId: request.QuizId,
            Status: QuizStatus.Draft,
            PublishedAt: null,
            AlreadyDraft: alreadyDraft));
    }
}
