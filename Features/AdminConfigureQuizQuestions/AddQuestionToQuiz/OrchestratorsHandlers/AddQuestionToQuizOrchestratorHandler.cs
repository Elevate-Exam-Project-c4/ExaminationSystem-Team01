using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.AdminConfigureQuizQuestions.AddQuestionToQuiz.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.AddQuestionToQuiz.Orchestrators;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.Questions;
using exam_system.Features.Questions.GetQuestionById.Queries;
using exam_system.Features.Quizzes.IsQuizLockedService.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.AddQuestionToQuiz.OrchestratorsHandlers
{
    public class AddQuestionToQuizOrchestratorHandler : IRequestHandler<AddQuestionToQuizOrchestrator, RequestResponse<bool>>
    {
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
        private readonly IMediator _mediator;
        public AddQuestionToQuizOrchestratorHandler(IMediator mediator, IGenericRepository<QuizQuestion> quizQuestionRepository)
        {
            _mediator = mediator;
            _quizQuestionRepository = quizQuestionRepository;
        }
        public async Task<RequestResponse<bool>> Handle(AddQuestionToQuizOrchestrator request, CancellationToken cancellationToken)
        {
            // check if the quiz exists
            //var quizz = _mediator.Send(new);
            
            // check if the question exists
            var question = await _mediator.Send(new GetQuestionByIdQuery(request.QuestionId), cancellationToken);
            if(question == null)
            {
                return RequestResponse<bool>.Fail(QuestionErrors.NotFound(request.QuestionId));
            }
            // check if the quiz is locked
            var quiz = await _mediator.Send(new IsQuizLockedQuery(request.QuizId), cancellationToken);
            if (quiz == null)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizIsLocked);
            }
            // check if the question is active
            //if(question.Status == QuestionStatus.Inactive || question.Status == QuestionStatus.Draft)
            //{
            //    return RequestResponse<bool>.Fail(QuizQuestionErrors.UnReadyQuestion);
            //}
            // check if the question is already added to the quiz
            var quizQuestionExist = _quizQuestionRepository.GetAll()
                .Where(qq => qq.QuestionId == request.QuestionId && qq.QuizId == request.QuizId)
                .Any();
            if(quizQuestionExist)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.DuplicatedQuizQuestion);
            }
            // check the order index of the question in the quiz
            var quizQuestionsCount = _quizQuestionRepository.GetAll().Count(q => q.QuizId == request.QuizId);
            if (request.QuestionOrder < 0 || request.QuestionOrder - quizQuestionsCount > 1)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.InvalidQuestionOrder);
            }
            // add the question to the quiz
            return await _mediator.Send(new AddQuestionToQuizCommand(request.QuestionId, request.QuizId, request.QuestionOrder), cancellationToken);
        }
    }
}
