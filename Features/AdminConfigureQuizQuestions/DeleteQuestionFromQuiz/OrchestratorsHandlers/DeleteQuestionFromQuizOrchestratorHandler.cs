using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionFromQuiz.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionFromQuiz.Orchestrators;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.AdminConfigureQuizQuestions.GetQuizQuestionById.Queries;
using exam_system.Features.Questions;
using exam_system.Features.Questions.GetQuestionById.Queries;
using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Quizzes.IsQuizLockedService.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionFromQuiz.OrchestratorsHandlers
{
    public class DeleteQuestionFromQuizOrchestratorHandler : IRequestHandler<DeleteQuestionFromQuizOrchestrator, RequestResponse<bool>>
    {
        private readonly IMediator _mediator;
        public DeleteQuestionFromQuizOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<RequestResponse<bool>> Handle(DeleteQuestionFromQuizOrchestrator request, CancellationToken cancellationToken)
        {
            // check if the quiz exists
            var quiz = await _mediator.Send(new GetQuizDetailQuery(request.QuizId), cancellationToken);
            if(!quiz.Success)
            {
                return RequestResponse<bool>.Fail(quiz.Errors.ToArray());
            }

            // check if the question exists
            var question = await _mediator.Send(new GetQuestionByIdQuery(request.QuestionId), cancellationToken);
            if (!question.Success)
            {
                return RequestResponse<bool>.Fail(question.Errors.ToArray());
            }
            // check if the quiz is locked
            var Quiz = await _mediator.Send(new IsQuizLockedQuery(request.QuizId), cancellationToken);
            if (!Quiz.Success)
            {
                return RequestResponse<bool>.Fail(Quiz.Errors.ToArray());
            }
            if (Quiz.Data)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizIsLocked);
            }

            var quizQuestion = await _mediator.Send(new GetQuizQuestionByIdQuery(request.QuizId, request.QuestionId) , cancellationToken);
            if(!quizQuestion.Success)
            {
                return RequestResponse<bool>.Fail(quizQuestion.Errors.ToArray());
            }

            return await _mediator.Send(new DeleteQuestionFromQuizCommand(request.QuestionId, request.QuizId), cancellationToken);
        }
    }
}
