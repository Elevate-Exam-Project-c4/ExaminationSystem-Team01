using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.ClearQuizQuestions.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.ClearQuizQuestions.Orchestrators;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.Quizzes.IsQuizLockedService.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.ClearQuizQuestions.OrchestratorsHandlers
{
    public class ClearQuizQuestionsOrchestratorHandler : IRequestHandler<ClearQuizQuestionsOrchestrator, RequestResponse<bool>>
    {
        private readonly IMediator _mediator;
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
        public ClearQuizQuestionsOrchestratorHandler(IMediator mediator, IGenericRepository<QuizQuestion> quizQuestionRepository)
        {
            _mediator = mediator;
            _quizQuestionRepository = quizQuestionRepository;
        }
        public async Task<RequestResponse<bool>> Handle(ClearQuizQuestionsOrchestrator request, CancellationToken cancellationToken)
        {
            // check if the quiz exists
            //var quizz = _mediator.Send(new);

            // check if the quiz is locked
            var quiz = await _mediator.Send(new IsQuizLockedQuery(request.quizId), cancellationToken);
            if (quiz == null)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizIsLocked);
            }
            return await _mediator.Send(new ClearQuizQuestionsCommand(request.quizId), cancellationToken);
        }
    }
}

