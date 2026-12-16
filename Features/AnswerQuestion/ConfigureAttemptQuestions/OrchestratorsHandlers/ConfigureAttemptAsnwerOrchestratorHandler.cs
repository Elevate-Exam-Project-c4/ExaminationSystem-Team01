using exam_system.Domain.Enums;
using exam_system.Features.AnswerQuestion.ConfigureAttemptQuestions.Orchestrators;
using exam_system.Features.AnswerQuestion.Errors;
using exam_system.Features.AnswerQuestion.SaveAttemptAnswer.Commands;
using exam_system.Features.AnswerQuestion.UpdateAttemptAnswer.Commands;
using exam_system.Features.AttemptAnswers.GetAttemptAnswerById.Queries;
using exam_system.Features.AttemptQuestion.GetAttemptQuestionById.Queries;
using exam_system.Features.AttemptQuestionChoice.GetAttemptQuestionChoiceById.Queries;
using exam_system.Features.Attempts.GetStudentActiveAttempt.Query;
using exam_system.Features.Choices.GetChoiceById;
using exam_system.Features.GetCurrentUser.Queries;
using exam_system.Features.Questions;
using exam_system.Features.Questions.GetQuestionById.Queries;
using exam_system.Features.QuizAttempts.GetQuizAttemptById.Queries;
using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.IdentityModel.Abstractions;

namespace exam_system.Features.AnswerQuestion.ConfigureAttemptQuestions.OrchestratorsHandlers
{
    public class ConfigureAttemptAsnwerOrchestratorHandler : IRequestHandler<ConfigureAttemptAsnwerOrchestrator, RequestResponse<bool>>
    {
        private readonly IMediator _mediator;
        public ConfigureAttemptAsnwerOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<RequestResponse<bool>> Handle(ConfigureAttemptAsnwerOrchestrator request, CancellationToken cancellationToken)
        {
            // 1. Validate request IDs
            if (request.attemptId == Guid.Empty)
                return RequestResponse<bool>.Fail(AnswerQuestionErrors.InvalidAttemptId);
            if (request.questionId == Guid.Empty)
                return RequestResponse<bool>.Fail(AnswerQuestionErrors.InvalidQuestionId);
            // get current user Id
            var userId = await _mediator.Send(new GetCurrentUserQuery(), cancellationToken);
            if (!userId.Success)
                return RequestResponse<bool>.Fail(userId.Errors.ToArray());

            // 2. Get attempt by AttemptId and authenticated StudentId
            var attempt = await _mediator.Send(new GetQuizAttemptByIdQuery(request.attemptId), cancellationToken);
            if(!attempt.Success)
                return RequestResponse<bool>.Fail(attempt.Errors.ToArray());

            // 3. Validate attempt ownership
            if(attempt.Data.StudentId.ToString() != userId.Data)
                return RequestResponse<bool>.Fail(AnswerQuestionErrors.AttemptNotOwned);

            // 3.1 Validate attempt status
            if (attempt.Data.Status != AttemptStatus.InProgress)
                return RequestResponse<bool>.Fail(AnswerQuestionErrors.AttemptNotActive);
            var now = DateTime.UtcNow;
            // 3.2 Validate attempt deadline
            if (attempt.Data.Deadline <= now)
                return RequestResponse<bool>.Fail(AnswerQuestionErrors.DeadlineExpired);

            if (request.selectedChoiceId is Guid choiceId)
            {
                if (choiceId == Guid.Empty)
                {
                    return RequestResponse<bool>.Fail(AnswerQuestionErrors.InvalidSelectedChoice);
                }
                var isValidChoice = await _mediator.Send(new GetAttemptQuestionChoiceByIdQuery(request.attemptId, request.questionId, choiceId), cancellationToken);
                if (!isValidChoice.Success)
                    return RequestResponse<bool>.Fail(isValidChoice.Errors.ToArray());
            }

            // 4. Get AttemptQuestion by AttemptId and QuestionId
            var question = await _mediator.Send(new GetAttemptQuestionByIdQuery(request.attemptId , request.questionId) , cancellationToken);
            if(!question.Success)
            {
                return RequestResponse<bool>.Fail(question.Errors.ToArray());
            }

            // 5. Validate question is the current question
            //                  check if question from quiz attempt == question from attempt question
            if(attempt.Data.AttemptId != question.Data.AttemptId)
                return RequestResponse<bool>.Fail(AnswerQuestionErrors.AttemptNotOwned);

            if(question.Data.OrderIndex != attempt.Data.CurrentQuestionIndex)
                return RequestResponse<bool>.Fail(AnswerQuestionErrors.InvalidQuestionId);

            var questionAnswer = await _mediator.Send(new GetAttemptAnswerByIdQuery(request.attemptId , request.questionId), cancellationToken);
            if (!questionAnswer.Success)
                return RequestResponse<bool>.Fail(questionAnswer.Errors.ToArray());

            if(questionAnswer.Data is not null)
            {
                var isUpdated = await _mediator.Send(new UpdateAttemptAnswerCommand(request.attemptId, request.questionId, request.selectedChoiceId), cancellationToken);
                if(!isUpdated.Success)
                    return RequestResponse<bool>.Fail(isUpdated.Errors.ToArray());
                return RequestResponse<bool>.OK(true);
            }

            var isAdded = await _mediator.Send(new SaveAttemptAnswerCommand(request.attemptId, request.questionId, request.selectedChoiceId), cancellationToken);

            if (!isAdded.Success)
                return RequestResponse<bool>.Fail(isAdded.Errors.ToArray());
            return RequestResponse<bool>.OK(true);
        }
    }
}
