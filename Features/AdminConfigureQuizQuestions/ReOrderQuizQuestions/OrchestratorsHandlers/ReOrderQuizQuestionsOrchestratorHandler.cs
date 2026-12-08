using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.Queries;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.DTOs;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Orchestrators;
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
    public class ReOrderQuizQuestionsOrchestratorHandler : IRequestHandler<ReOrderQuizQuestionsOrchestrator, RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>>
    {
        private readonly IMediator _mediator;

        public ReOrderQuizQuestionsOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>> Handle(ReOrderQuizQuestionsOrchestrator request, CancellationToken cancellationToken)
        {
            // check if the quiz exists
            var Quiz = await _mediator.Send(new GetQuizDetailQuery(request.quizId), cancellationToken);
            if (!Quiz.Success)
            {
                return RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>.Fail(QuizQuestionErrors.QuizNotFound);
            }

            //// check if the question exists
            //var question = await _mediator.Send(new GetQuestionByIdQuery(request.QuestionId), cancellationToken);
            //if (question == null)
            //{
            //    return RequestResponse<bool>.Fail(QuestionErrors.NotFound(request.QuestionId));
            //}
            // check if the quiz is locked
            var quiz = await _mediator.Send(new IsQuizLockedQuery(request.quizId), cancellationToken);
            if (!quiz.Success)
            {
                return RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>.Fail(QuizQuestionErrors.QuizIsLocked);
            }

            //// compare between the provided questionIds and the existing questions in the quiz
            //var quizQuestions = _quizQuestionRepository.GetAll()
            //    .Where(qq => qq.QuizId == request.quizId)
            //    .OrderBy(qq => qq.OrderIndex)
            //    //.Select(qq => qq.QuestionId)
            //    .ToList();
            var quizQuestions = await _mediator.Send(new GetAllQuizQuestionsQuery(request.quizId , new PaginationRequest()));
            if(!quizQuestions.Success)
            {
                return RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>.Fail(QuizQuestionErrors.QuizNotFound);
            }

            var existingQuestionIds = quizQuestions
                .Data
                .Items
                .Select(qq => qq.QuestionId);

            if (request.questionIds.Count == 0
            || request.questionIds.Count != request.questionIds.Distinct().Count()
            || request.questionIds.Count != existingQuestionIds.Count()
            || !request.questionIds.ToHashSet().SetEquals(existingQuestionIds))

            {
                return RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>.Fail(QuizQuestionErrors.InvalidQuestions);
            }

            //// temp order to avoid duplicate order index
            //for (int i = 0; i < quizQuestions.Count; i++)
            //{
            //    for (int j = 0; j < request.questionIds.Count; j++)
            //    {
            //        if (quizQuestions[i].QuestionId == request.questionIds[j])
            //        {
            //            quizQuestions[i].OrderIndex = j + 1 + quizQuestions.Count;
            //            break;
            //        }
            //    }
            //}
            //await _unitOfWork.SaveChangesAsync(cancellationToken);

            //// final order with the correct order index
            //for (int i = 0; i < quizQuestions.Count; i++)
            //{
            //    for (int j = 0; j < request.questionIds.Count; j++)
            //    {
            //        if (quizQuestions[i].QuestionId == request.questionIds[j])
            //        {
            //            quizQuestions[i].OrderIndex = j + 1;
            //            break;
            //        }
            //    }
            //}


            //var finalOrderedQuestions = quizQuestions
            //    .Select(qq => new ReOrderedQuizQuestionDTO
            //    {
            //        QuizId = qq.QuizId,
            //        QuestionId = qq.QuestionId,
            //        OrderIndex = qq.OrderIndex
            //    }).ToList();

            //await _unitOfWork.SaveChangesAsync(cancellationToken);

            //var paginatedResult = await finalOrderedQuestions.ToPagedResultAsync(request.paginationRequest, cancellationToken);
            //Get existing quiz questions
            

            return await _mediator.Send(new ReOrderQuizQuestionsCommand(request.quizId, request.questionIds, request.paginationRequest)); 
        }
    }
}
