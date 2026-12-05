using exam_system.Features.Questions.DeleteQuestion.Commands;
using exam_system.Features.Questions.DeleteQuestion.Orchestrators;
using exam_system.Features.Questions.IsQuestionLockedService.Queries;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Questions.DeleteQuestion.OrchestratorHandlers
{
    public class DeleteQuestionOrchestratorHandler : IRequestHandler<DeleteQuestionOrchestrator, RequestResponse<bool>>
    {
        private readonly IMediator _mediator;
        public DeleteQuestionOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<RequestResponse<bool>> Handle(DeleteQuestionOrchestrator request, CancellationToken cancellationToken)
        {
            // check if the question is locked
            var isQuestionLockedResponse = await _mediator.Send(new IsQuestionLockedQuery(request.Id), cancellationToken);
            // if locked, return a failure response
            if (isQuestionLockedResponse.Data)
            {
                return RequestResponse<bool>.Fail(QuestionErrors.LockedQuestion(request.Id));
            }
            // if not locked, proceed to delete the question
            return await _mediator.Send(new DeleteQuestionCommand(request.Id), cancellationToken);

        }
    }
}
