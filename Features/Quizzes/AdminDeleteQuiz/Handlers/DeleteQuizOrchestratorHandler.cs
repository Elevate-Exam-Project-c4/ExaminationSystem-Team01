using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminDeleteQuiz.Commands;
using exam_system.Features.Quizzes.AdminDeleteQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Handlers
{
    public class DeleteQuizOrchestratorHandler : IRequestHandler<DeleteQuizOrchestrator, RequestResponse>
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteQuizOrchestratorHandler(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse> Handle(DeleteQuizOrchestrator request, CancellationToken cancellationToken)
        {
            if (request.id == Guid.Empty)
            {
                return RequestResponse.Fail(
                    Error.Validation(
                        "Quiz.InvalidId",
                        "A valid quiz identifier is required.",
                        "quizId"));
            }

            var quizResult = await _mediator.Send(new GetQuizDetailQuery(request.id));

            if (!quizResult.Success)
            {
                return RequestResponse.Fail(quizResult.Errors.ToArray());
            }

            var quiz = quizResult.Data;

            //Only Draft quizzes can be deleted
            if (quiz.Status != QuizStatus.Draft)
            {
                return RequestResponse.Fail(
                    Error.Conflict(
                        "Quiz.NotDraft",
                        "Only draft quizzes can be deleted."));
            }

            //Reject active attempts
            if (quiz.HasInProgressAttempts)
            {
                return RequestResponse.Fail(
                    Error.Conflict(
                        "Quiz.HasActiveAttempt",
                        "A quiz cannot be deleted while an attempt is in progress."));
            }


            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
              
                var detachResult = await _mediator.Send(new DetachQuizQuestionsCommand(request.id), cancellationToken);

                if (!detachResult.Success)
                {
                    if (_unitOfWork.HasActiveTransaction)
                        await _unitOfWork.RollbackAsync(CancellationToken.None);

                    return RequestResponse.Fail(
                        detachResult.Errors.ToArray());
                }

       
                var deleteResult = await _mediator.Send(new DeleteQuizCommand(request.id),cancellationToken);

                if (!deleteResult.Success)
                {
                    if (_unitOfWork.HasActiveTransaction)
                        await _unitOfWork.RollbackAsync(CancellationToken.None);

                    return RequestResponse.Fail(
                        deleteResult.Errors.ToArray());
                }

                // Commit both operations
                await _unitOfWork.CommitAsync(cancellationToken);

                return RequestResponse.OK();
            }
            catch
            {
                if (_unitOfWork.HasActiveTransaction)
                {
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                }
                return RequestResponse.Fail(Error.Unexpected(
                    "Quiz.DeleteFailed",
                    "An unexpected error occurred while deleting the quiz."));
                    }
        }
    }
}
