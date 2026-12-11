using exam_system.Features.Questions.DeleteQuestion.Commands;
using exam_system.Features.Questions.IsQuestionLockedService.Queries;
using exam_system.Features.Questions.UpdateQuestions.Commands;
using exam_system.Features.Questions.UpdateQuestions.Orchestrators;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Questions.UpdateQuestions.OrchestratorHandlers
{
    public class UpdateQuestionOrchestratorHandler : IRequestHandler<UpdateQuestionOrchestrator, RequestResponse<Guid>>
    {
        private readonly IMediator _mediator;
        public UpdateQuestionOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<RequestResponse<Guid>> Handle(UpdateQuestionOrchestrator request, CancellationToken cancellationToken)
        {
            // check if the question is locked
            var isQuestionLockedResponse = await _mediator.Send(new IsQuestionLockedQuery(request.Id), cancellationToken);
            // if locked, return a failure response
            if (isQuestionLockedResponse.Data)
            {
                return RequestResponse<Guid>.Fail(QuestionErrors.LockedQuestion(request.Id));
            }
            // if not locked, proceed to update the question
            return await _mediator.Send(new UpdateQuestionCommand(request.Id, request.Text, request.Explanation , request.Status), cancellationToken);
        }
    }
}
