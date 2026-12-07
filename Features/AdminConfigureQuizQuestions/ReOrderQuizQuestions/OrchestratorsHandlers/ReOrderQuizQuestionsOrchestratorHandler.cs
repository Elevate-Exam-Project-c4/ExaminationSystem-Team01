using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.DTOs;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Orchestrators;
using exam_system.Features.Questions;
using exam_system.Features.Questions.GetQuestionById.Queries;
using exam_system.Features.Quizzes.IsQuizLockedService.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using System.Security.Cryptography;

namespace exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.OrchestratorsHandlers
{
    public class ReOrderQuizQuestionsOrchestratorHandler : IRequestHandler<ReOrderQuizQuestionsOrchestrator, RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>>
    {
        private readonly IMediator _mediator;
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;

        public ReOrderQuizQuestionsOrchestratorHandler(IMediator mediator, IGenericRepository<QuizQuestion> quizQuestionRepository)
        {
            _mediator = mediator;
            _quizQuestionRepository = quizQuestionRepository;
        }
        public async Task<RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>> Handle(ReOrderQuizQuestionsOrchestrator request, CancellationToken cancellationToken)
        {
            // check if the quiz exists
            //var quizz = _mediator.Send(new);

            //// check if the question exists
            //var question = await _mediator.Send(new GetQuestionByIdQuery(request.QuestionId), cancellationToken);
            //if (question == null)
            //{
            //    return RequestResponse<bool>.Fail(QuestionErrors.NotFound(request.QuestionId));
            //}
            // check if the quiz is locked
            var quiz = await _mediator.Send(new IsQuizLockedQuery(request.quizId), cancellationToken);
            if (quiz == null)
            {
                return RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>.Fail(QuizQuestionErrors.QuizIsLocked);
            }

            if(request.questionIds is null)
            {
                return RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>.Fail(QuizQuestionErrors.InvalidQuestions);
            }
            //// compare between the provided questionIds and the existing questions in the quiz
            //var quizQuestions = _quizQuestionRepository.GetAll()
            //    .Where(qq => qq.QuizId == request.quizId)
            //    .OrderBy(qq => qq.OrderIndex)
            //    //.Select(qq => qq.QuestionId)
            //    .ToList();
            var quizQuestions = _quizQuestionRepository.GetAll()
                .Where(qq => qq.QuizId == request.quizId)
                .ToList();

            var existingQuestionIds = quizQuestions.Select(qq => qq.QuestionId);

            if (request.questionIds is null || !request.questionIds.ToHashSet().SetEquals(existingQuestionIds))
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
