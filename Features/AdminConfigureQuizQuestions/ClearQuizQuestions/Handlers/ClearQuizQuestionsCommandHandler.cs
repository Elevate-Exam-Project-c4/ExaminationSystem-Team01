using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.ClearQuizQuestions.Commands;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.Quizzes.IsQuizLockedService.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.AdminConfigureQuizQuestions.ClearQuizQuestions.Handlers
{
    public class ClearQuizQuestionsCommandHandler : IRequestHandler<ClearQuizQuestionsCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
        private readonly IUnitOfWork _unitOfWork;
        public ClearQuizQuestionsCommandHandler(IGenericRepository<QuizQuestion> quizQuestionRepository, IUnitOfWork unitOfWork)
        {
            _quizQuestionRepository = quizQuestionRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<bool>> Handle(ClearQuizQuestionsCommand request, CancellationToken cancellationToken)
        {
            var quizQuestions = await _quizQuestionRepository.GetAll()
                                .Where(qq => qq.QuizId == request.quizId)
                                .ToListAsync(cancellationToken);

            if (quizQuestions.Count == 0)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.QuizOrQuestionNotFound);
            }
            foreach (var quizQuestion in quizQuestions)
            {
                _quizQuestionRepository.Delete(quizQuestion);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<bool>.OK(true);
        }
    }
}
