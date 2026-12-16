using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.AdminConfigureQuizQuestions.AddQuestionToQuiz.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.AddQuestionToQuiz.Orchestrators;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.Queries;
using exam_system.Features.AdminConfigureQuizQuestions.GetQuizQuestionById.Queries;
using exam_system.Features.Questions;
using exam_system.Features.Questions.GetQuestionById.Queries;
using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Quizzes.IsQuizLockedService.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.AddQuestionToQuiz.OrchestratorsHandlers
{
    public class AddQuestionToQuizOrchestratorHandler : IRequestHandler<AddQuestionToQuizOrchestrator, RequestResponse<bool>>
    {
        private readonly IMediator _mediator;
        public AddQuestionToQuizOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<RequestResponse<bool>> Handle(AddQuestionToQuizOrchestrator request, CancellationToken cancellationToken)
        {
            // check if the quiz exists
            var Quiz = await _mediator.Send(new GetQuizDetailQuery(request.QuizId), cancellationToken);
            if (!Quiz.Success)
            {
                return RequestResponse<bool>.Fail(Quiz.Errors.ToArray());
            }

            // check if the question exists
            var question = await _mediator.Send(new GetQuestionByIdQuery(request.QuestionId), cancellationToken);
            if(!question.Success)
            {
                return RequestResponse<bool>.Fail(question.Errors.ToArray());
            }
            // check if the question is active
            if (question.Data.Status == QuestionStatus.Inactive)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.UnReadyQuestion);
            }

            // check if the quiz is locked
            var quiz = await _mediator.Send(new IsQuizLockedQuery(request.QuizId), cancellationToken);
            if (!quiz.Success)
            {
                return RequestResponse<bool>.Fail(quiz.Errors.ToArray());
            }
            if (quiz.Data)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizIsLocked);
            }
            // check if the question is already added to the quiz
            var quizQuestionExist = await _mediator.Send(new GetQuizQuestionByIdQuery(request.QuizId, request.QuestionId), cancellationToken);

            if (quizQuestionExist.Success)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.DuplicatedQuizQuestion);
            }

            // check the order index of the question in the quiz
            var quizQuestions = await _mediator.Send(new GetAllQuizQuestionsQuery(request.QuizId, new PaginationRequest()) ,cancellationToken);
            if(!quizQuestions.Success)
            {
                return RequestResponse<bool>.Fail(quizQuestions.Errors.ToArray());
            }

            var quizQuestionsCount = quizQuestions.Data.TotalCount;
            if (request.QuestionOrder < 0 || request.QuestionOrder - quizQuestionsCount > 1)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.InvalidQuestionOrder);
            }
            // add the question to the quiz
            return await _mediator.Send(new AddQuestionToQuizCommand(request.QuestionId, request.QuizId, request.QuestionOrder), cancellationToken);
        }
    }
}
