using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.AdminConfigureQuizQuestions.UpdateQuestionOrderIndex.Command;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.AdminConfigureQuizQuestions.UpdateQuestionOrderIndex.Handler
{
    public class UpdateQuestionOrderIndexAfterOffsetCommandHandler : IRequestHandler<UpdateQuestionOrderIndexAfterOffsetCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
        private readonly IUnitOfWork _unitOfWork;
        public UpdateQuestionOrderIndexAfterOffsetCommandHandler(IGenericRepository<QuizQuestion> quizQuestionRepository, IUnitOfWork unitOfWork)
        {
            _quizQuestionRepository = quizQuestionRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<bool>> Handle(UpdateQuestionOrderIndexAfterOffsetCommand request, CancellationToken cancellationToken)
        {
            if (request.questionId == Guid.Empty)
                return RequestResponse<bool>.Fail(QuizQuestionErrors.InvalidQuestionId);

            var quizQuestions = await _quizQuestionRepository.GetAll()
                .Where(qq => qq.QuizId == request.quizId)
                .ToListAsync(cancellationToken);

            var taken = quizQuestions.Any(q => q.OrderIndex == request.orderIndex);
            if(request.orderIndex <= 1 || taken)
            {
                return RequestResponse<bool>.Fail(QuizQuestionErrors.InvalidQuestionOrder);
            }
            var question = quizQuestions.Where(qq => qq.QuestionId == request.questionId)
                .FirstOrDefault();

            if(question is null)
                return RequestResponse<bool>.Fail(QuizQuestionErrors.QuestionNotFound);

            question.OrderIndex = request.orderIndex;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<bool>.OK(true);
        }
    }
}
