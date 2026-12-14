using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.ClearQuizQuestions.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.ClearQuizQuestions.Orchestrators;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Quizzes.IsQuizLockedService.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.ClearQuizQuestions.OrchestratorsHandlers
{
    public class ClearQuizQuestionsOrchestratorHandler : IRequestHandler<ClearQuizQuestionsOrchestrator, RequestResponse<bool>>
    {
        private readonly IMediator _mediator;
        public ClearQuizQuestionsOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<RequestResponse<bool>> Handle(ClearQuizQuestionsOrchestrator request, CancellationToken cancellationToken)
        {
            // check if the quiz exists
            var Quiz = await _mediator.Send(new GetQuizDetailQuery(request.quizId), cancellationToken);
            if (!Quiz.Success)
            {
                return RequestResponse<bool>.Fail(Quiz.Errors.ToArray());
            }

            // check if the quiz is locked
            var quiz = await _mediator.Send(new IsQuizLockedQuery(request.quizId), cancellationToken);
            if (!quiz.Success)
            {
                return RequestResponse<bool>.Fail(quiz.Errors.ToArray());
            }
            if (quiz.Data)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizIsLocked);
            }

            return await _mediator.Send(new ClearQuizQuestionsCommand(request.quizId), cancellationToken);
        }
    }
}

