using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Quizzes.AdminDeleteQuiz.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Handlers
{
    public class DetachQuizQuestionsCommandHandler : IRequestHandler<DetachQuizQuestionsCommand, RequestResponse>
    {
        private readonly IGenericRepository<QuizQuestion> _quizRepository;
        private readonly IUnitOfWork _unitOfWork;
        public DetachQuizQuestionsCommandHandler(IGenericRepository<QuizQuestion> quizRepository, IUnitOfWork unitOfWork)
        {
            _quizRepository = quizRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse> Handle(DetachQuizQuestionsCommand request, CancellationToken cancellationToken)
        {
            var relationships =  _quizRepository.GetAllAsNoTracking().Where(x => x.QuizId == request.QuizId);

            foreach (var relationship in relationships)
            {
                _quizRepository.Delete(relationship);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse.OK();
        }
    }
}
