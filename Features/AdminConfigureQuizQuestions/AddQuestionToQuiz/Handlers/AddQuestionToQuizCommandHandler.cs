using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.AddQuestionToQuiz.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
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
            //if (request.QuestionId == Guid.Empty || request.QuizId == Guid.Empty)
            //{
            //    return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizOrQuestionNotFound);
            //}

            //check if the question already exists in the quiz
            var quizQuestion = await _quizQuestionRepository.GetAll()
                .FirstOrDefaultAsync(q => q.QuizId == request.QuizId && q.QuestionId == request.QuestionId, cancellationToken);
            if (quizQuestion is not null)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizOrQuestionNotFound);
            }


            var quizQuestions = _quizQuestionRepository.GetAll()
                .Where(q => q.QuizId == request.QuizId);

            // check if the order index is already taken
            var taken = await quizQuestions.AnyAsync(q => q.OrderIndex == request.QuestionOrder, cancellationToken);
            if (taken)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.InvalidQuestionOrder);
            }
            // get the max order index of the existing questions in the quiz
            var maxOrder = await quizQuestions.MaxAsync(q => (int?)q.OrderIndex , cancellationToken) ?? 0;

            _quizQuestionRepository.Add(new QuizQuestion
            {
                QuizId = request.QuizId,
                QuestionId = request.QuestionId,
                OrderIndex = request.QuestionOrder > 0 ? request.QuestionOrder : maxOrder + 1
            });
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<bool>.OK(true);
        }
    }
}
