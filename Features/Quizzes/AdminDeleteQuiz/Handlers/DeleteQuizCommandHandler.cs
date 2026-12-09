using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Quizzes.AdminDeleteQuiz.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Handlers
{
    public class DeleteQuizCommandHandler : IRequestHandler<DeleteQuizCommand, RequestResponse>
    {
        private readonly IGenericRepository<Quiz> _quizRepository;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteQuizCommandHandler(IGenericRepository<Quiz> quizRepository, IUnitOfWork unitOfWork)
        {
            _quizRepository = quizRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse> Handle(DeleteQuizCommand request, CancellationToken cancellationToken)
        {
            var quiz = await _quizRepository.GetByIdAsync(request.QuizId, cancellationToken);

            if (quiz is null)
            {
                return RequestResponse.Fail(
                    Error.NotFound(
                        "Quiz.NotFound",
                        "Quiz was not found."));
            }

            _quizRepository.Delete(quiz);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse.OK();
        }
    }
}
