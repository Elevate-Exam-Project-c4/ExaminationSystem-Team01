using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.AddQuestionToQuiz.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.AddQuestionToQuiz.Handlers
{
    public class AddQuestionToQuizCommandHandler : IRequestHandler<AddQuestionToQuizCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
        private readonly IUnitOfWork _unitOfWork;
        public AddQuestionToQuizCommandHandler(IGenericRepository<QuizQuestion> quizQuestionRepository, IUnitOfWork unitOfWork)
        {
            _quizQuestionRepository = quizQuestionRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<bool>> Handle(AddQuestionToQuizCommand request, CancellationToken cancellationToken)
        {
            //var quizQuestion = _quizQuestionRepository.GetAll().FirstOrDefault(q => q.QuizId == request.QuizId && q.QuestionId == request.QuestionId);
            //if (quizQuestion is null)
            //{
            //    return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizOrQuestionNotFound);
            //}
            if(request.QuestionId == Guid.Empty || request.QuizId == Guid.Empty)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizOrQuestionNotFound);
            }
            _quizQuestionRepository.Add(new QuizQuestion
            {
                QuizId = request.QuizId,
                QuestionId = request.QuestionId,
                OrderIndex = request.QuestionOrder > 0 ? request.QuestionOrder : _quizQuestionRepository.GetAll().Count(q => q.QuizId == request.QuizId) + 1
            });
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<bool>.OK(true);
        }
    }
}
