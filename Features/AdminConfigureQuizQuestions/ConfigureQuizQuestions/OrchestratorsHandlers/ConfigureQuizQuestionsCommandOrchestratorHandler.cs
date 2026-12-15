using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.AddQuestionsRangeToQuiz.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.AddQuestionToQuiz.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.ClearQuizQuestions.Orchestrators;
using exam_system.Features.AdminConfigureQuizQuestions.ConfigureQuizQuestions.Orchestrators;
using exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionFromQuiz.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionsRangeFromQuiz.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.Queries;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Orchestrators;
using exam_system.Features.AdminConfigureQuizQuestions.UpdateQuestionOrderIndex.Command;
using exam_system.Features.AdminConfigureQuizQuestions.ValidateQuestionIds.Queries;
using exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;
using exam_system.Features.Quizzes.IsQuizLockedService.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace exam_system.Features.AdminConfigureQuizQuestions.ConfigureQuizQuestions.OrchestratorsHandlers
{
    public class ConfigureQuizQuestionsCommandOrchestratorHandler : IRequestHandler<ConfigureQuizQuestionsCommandOrchestrator, RequestResponse<bool>>
    {
        private const int OFFSET = 1000;
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        public ConfigureQuizQuestionsCommandOrchestratorHandler(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<bool>> Handle(ConfigureQuizQuestionsCommandOrchestrator request, CancellationToken cancellationToken)
        {
            if(request.quizId == Guid.Empty)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.InvalidQuizId);
            }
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
            if (request.questionIds == null)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.InvalidQuestions);
            }
            if(request.questionIds.Count == 0)
            {
                var result = await _mediator.Send(new ClearQuizQuestionsOrchestrator(request.quizId), cancellationToken);
                if(!result.Success)
                {
                    return RequestResponse<bool>.Fail(result.Errors.ToArray());
                }
                return RequestResponse<bool>.OK(true);
            }
            if (request.questionIds.Distinct().Count() != request.questionIds.Count || request.questionIds.Any(q => q == Guid.Empty))
            {
                return RequestResponse<bool>.Fail(
                    QuizQuestionErrors.InvalidQuestions
                );
            }

            var existingQuestions = await _mediator.Send(new GetAllQuizQuestionIDsWithOutPaginationQuery(request.quizId), cancellationToken);
            if(!existingQuestions.Success)
            {
                return RequestResponse<bool>.Fail(existingQuestions.Errors.ToArray());
            }
            // Validate that all requested questions exist
            var validationResult = await _mediator.Send(new ValidateQuestionIdsQuery(request.questionIds),cancellationToken);

            if (!validationResult.Success)
            {
                return RequestResponse<bool>.Fail(validationResult.Errors.ToArray());
            }

            // Check if all requested IDs exist
            if (validationResult.Data.Count != request.questionIds.Count)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.InvalidQuestions);
            }

            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try 
            {
                var existingQuestionIDs = existingQuestions.Data.Select(q => q.QuestionId).ToList();
                var questionsToAdd = request.questionIds.Except(existingQuestionIDs).ToList();
                var questionsToDelete = existingQuestionIDs.Except(request.questionIds).ToList();
                var retainedQuestionIds = existingQuestionIDs.Intersect(request.questionIds).ToList();

                var questionOdersDict = request.questionIds
                .Select((q, index) => new 
                { 
                    QuestionId = q,
                    OrderIndex = index + 1 
                }).ToDictionary
                (
                    q => q.QuestionId,
                    q => q.OrderIndex
                );

                var dictToAdd = questionsToAdd.ToDictionary
                (
                    q => q,
                    q => questionOdersDict[q]
                );

                if(questionsToDelete.Count > 0)
                {
                    // Delete questions from the quiz
                    var deleteResult = await _mediator.Send(new DeleteQuestionsRangeFromQuizCommand(request.quizId, questionsToDelete), cancellationToken);
                    if (!deleteResult.Success)
                    {
                        await _unitOfWork.RollbackAsync(CancellationToken.None);

                        return RequestResponse<bool>.Fail(deleteResult.Errors.ToArray());
                    }
                }
                if (retainedQuestionIds.Count > 0)
                {
                    var offset = request.questionIds.Count + OFFSET;
                    for (int i = 0; i < retainedQuestionIds.Count; i++)
                    {
                        var updateResult = await _mediator.Send(new UpdateQuestionOrderIndexAfterOffsetCommand(request.quizId, retainedQuestionIds[i], offset + i), cancellationToken);
                        if (!updateResult.Success)
                        {
                            await _unitOfWork.RollbackAsync(CancellationToken.None);
                            return RequestResponse<bool>.Fail(updateResult.Errors.ToArray());
                        }
                    }
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }
                if(questionsToAdd.Count > 0)
                {
                    // Add new questions to the quiz
                    var addResult = await _mediator.Send(new AddQuestionsRangeToQuizCommand(request.quizId, dictToAdd), cancellationToken);
                    if (!addResult.Success)
                    {
                        await _unitOfWork.RollbackAsync(CancellationToken.None);
                        return RequestResponse<bool>.Fail(addResult.Errors.ToArray());
                    }
                }
                // reorder after adding new questions
                var orderResult = await _mediator.Send(new ReOrderQuizQuestionsOrchestrator(request.quizId, request.questionIds), cancellationToken);
                if (!orderResult.Success)
                {
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                    return RequestResponse<bool>.Fail(orderResult.Errors.ToArray());
                }
                
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);
                return RequestResponse<bool>.OK(true);
            }
            catch
            {
                if (_unitOfWork.HasActiveTransaction)
                {
                    await _unitOfWork.RollbackAsync(
                        CancellationToken.None);
                }

                throw;
            }
        }
    }
}
