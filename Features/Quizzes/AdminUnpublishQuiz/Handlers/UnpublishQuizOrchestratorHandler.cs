using exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Handlers;

public sealed class UnpublishQuizOrchestratorHandler : IRequestHandler<UnpublishQuizOrchestratorCommand, RequestResponse>
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;

    public UnpublishQuizOrchestratorHandler(IMediator mediator, IUnitOfWork unitOfWork)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse> Handle(UnpublishQuizOrchestratorCommand request, CancellationToken cancellationToken)
    {
        var utcNow = DateTime.UtcNow;

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            // Persist the Draft transition first so SQL Server holds a row lock on the quiz before checking attempts.
            var unpublishResult = await _mediator.Send(new UnpublishQuizCommand(request.QuizId), cancellationToken);
            if (!unpublishResult.Success)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
                return RequestResponse.Fail(unpublishResult.Errors.ToArray());
            }

            if (!unpublishResult.Data)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
                return RequestResponse.OK();
            }

            var finalizeResult = await _mediator.Send(
                new FinalizeExpiredQuizAttemptsCommand(request.QuizId, utcNow),
                cancellationToken);

            if (!finalizeResult.Success)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
                return finalizeResult;
            }

            var activeAttemptsResult = await _mediator.Send(new HasActiveQuizAttemptsQuery(request.QuizId), cancellationToken);
            if (!activeAttemptsResult.Success)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
                return RequestResponse.Fail(activeAttemptsResult.Errors.ToArray());
            }

            if (activeAttemptsResult.Data)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
                return RequestResponse.Fail(
                    Error.Conflict("Quiz.ActiveAttempts",
                        "Cannot unpublish quiz while one or more students have an in-progress attempt."));
            }

            await _unitOfWork.CommitAsync(cancellationToken);
            return RequestResponse.OK();
        }
        catch
        {
            if (_unitOfWork.HasActiveTransaction)
            {
                await _unitOfWork.RollbackAsync(CancellationToken.None);
            }

            throw;
        }
    }
}
