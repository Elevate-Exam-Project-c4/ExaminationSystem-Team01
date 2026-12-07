using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionFromQuiz.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.Questions;
using exam_system.Features.Questions.GetQuestionById.Queries;
using exam_system.Features.Quizzes.IsQuizLockedService.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore.Metadata;
using Org.BouncyCastle.Security;

namespace exam_system.Features.AdminConfigureQuizQuestions.DeleteQuestionFromQuiz.Handlers
{
    public class DeleteQuestionFromQuizCommandHandler : IRequestHandler<DeleteQuestionFromQuizCommand, RequestResponse<bool>>
    {
        private readonly IMediator _mediator;
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
        private readonly IUnitOfWork _unitOfWork;       
        public DeleteQuestionFromQuizCommandHandler(IMediator mediator, IGenericRepository<QuizQuestion> quizQuestionRepository, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _quizQuestionRepository = quizQuestionRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<bool>> Handle(DeleteQuestionFromQuizCommand request, CancellationToken cancellationToken)
        {
            var quizQuestion = _quizQuestionRepository.GetAll().FirstOrDefault(q => q.QuizId == request.QuizId && q.QuestionId == request.QuestionId);
            if (quizQuestion is null)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizOrQuestionNotFound);
            }
            _quizQuestionRepository.Delete(new QuizQuestion
            {
                QuizId = request.QuizId,
                QuestionId = request.QuestionId
            });
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<bool>.OK(true);
        }
    }
}
