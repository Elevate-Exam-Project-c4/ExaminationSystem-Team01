using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.Queries;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.DTOs;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Orchestrators;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Queries;
using exam_system.Features.Questions;
using exam_system.Features.Questions.GetQuestionById.Queries;
using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Quizzes.IsQuizLockedService.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.OrchestratorsHandlers
{
    public class ReOrderQuizQuestionsOrchestratorHandler : IRequestHandler<ReOrderQuizQuestionsOrchestrator, RequestResponse<bool>>
    {
        private readonly IMediator _mediator;

        public ReOrderQuizQuestionsOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<RequestResponse<bool>> Handle(ReOrderQuizQuestionsOrchestrator request, CancellationToken cancellationToken)
        {
            // check if the quiz exists
            var Quiz = await _mediator.Send(new GetQuizDetailQuery(request.quizId), cancellationToken);
            if (!Quiz.Success)
            {
                return RequestResponse<bool>.Fail(Quiz.Errors.ToArray());
            }
            var quiz = await _mediator.Send(new IsQuizLockedQuery(request.quizId), cancellationToken);
            if (!quiz.Success)
            {
                return RequestResponse<bool>.Fail(quiz.Errors.ToArray());
            }
            if (quiz.Data)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizIsLocked);
            }

            var quizQuestions = await _mediator.Send(new GetAllQuizQuestionsQuery(request.quizId, new PaginationRequest()), cancellationToken);
            if (!quizQuestions.Success)
            {
                return RequestResponse<bool>.Fail(quizQuestions.Errors.ToArray());
            }

            var existingQuestionsIds = await _mediator.Send(new GetAllQuizQuestionIDsWithOutPaginationQuery(request.quizId), cancellationToken);
            if (!existingQuestionsIds.Success)
            {
                return RequestResponse<bool>.Fail(existingQuestionsIds.Errors.ToArray());
            }
            if (request.questionIds is null)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.InvalidQuestions);
            }
            if (request.questionIds.Count != request.questionIds.Distinct().Count()
            || request.questionIds.Count != existingQuestionsIds.Data.Count()
            || !request.questionIds.ToHashSet()
                                   .SetEquals(existingQuestionsIds.Data
                                   .Select(q => q.QuestionId)))

            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.InvalidQuestions);
            }

            var result = await _mediator.Send(new ReOrderQuizQuestionsCommand(request.quizId, request.questionIds), cancellationToken);
            if (!result.Success)
            {
                return RequestResponse<bool>.Fail(result.Errors.ToArray());
            }
            return RequestResponse<bool>.OK(true);
            
        }
    }
}
