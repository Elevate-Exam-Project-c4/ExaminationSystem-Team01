using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionFromQuiz.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.Questions;
using exam_system.Features.Questions.GetQuestionById.Queries;
using exam_system.Features.Quizzes.IsQuizLockedService.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionFromQuiz.OrchestratorsHandlers
{
    public class DeleteQuestionFromQuizOrchestratorHandler : IRequestHandler<DeleteQuestionFromQuizCommand, RequestResponse<bool>>
    {
        private readonly IMediator _mediator;
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
        public DeleteQuestionFromQuizOrchestratorHandler(IMediator mediator, IGenericRepository<QuizQuestion> quizQuestionRepository)
        {
            _mediator = mediator;
            _quizQuestionRepository = quizQuestionRepository;
        }
        public async Task<RequestResponse<bool>> Handle(DeleteQuestionFromQuizCommand request, CancellationToken cancellationToken)
        {
            // check if the quiz exists
            //var quizz = _mediator.Send(new);

            // check if the question exists
            var question = await _mediator.Send(new GetQuestionByIdQuery(request.QuestionId), cancellationToken);
            if (question == null)
            {
                return RequestResponse<bool>.Fail(QuestionErrors.NotFound(request.QuestionId));
            }
            // check if the quiz is locked
            var quiz = await _mediator.Send(new IsQuizLockedQuery(request.QuizId), cancellationToken);
            if (quiz == null)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizIsLocked);
            }
            var quizQuestionExist = _quizQuestionRepository.GetAll()
                .Where(qq => qq.QuestionId == request.QuestionId && qq.QuizId == request.QuizId)
                .Any();
            if (!quizQuestionExist)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizOrQuestionNotFound);
            }

            return await _mediator.Send(new DeleteQuestionFromQuizCommand(request.QuestionId, request.QuizId), cancellationToken);
        }
    }
}
