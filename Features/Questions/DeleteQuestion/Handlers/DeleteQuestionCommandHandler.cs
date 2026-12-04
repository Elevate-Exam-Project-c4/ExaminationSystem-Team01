using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Interfaces.QuestionInterfaces;
using exam_system.Features.Questions.DeleteQuestion.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Questions.DeleteQuestion.Handlers
{
    public class DeleteQuestionCommandHandler : IRequestHandler<DeleteQuestionCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<Question> _questionRepository;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteQuestionCommandHandler(IGenericRepository<Question> questionRepository, IUnitOfWork unitOfWork)
        {
            _questionRepository = questionRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<bool>> Handle(DeleteQuestionCommand request, CancellationToken cancellationToken)
        {
            var question = await _questionRepository.GetByIdAsync(request.Id, cancellationToken);
            if(question is null)
            {
                return RequestResponse<bool>.Fail(QuestionErrors.NotFound(request.Id));
            }
            //if (await _questionRepository.IsQuestionLocked(request.Id))
            //{
            //    return RequestResponse<bool>.Fail(QuestionErrors.LockedQuestion(request.Id));
            //}
            _questionRepository.Delete(question);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<bool>.OK(true);
        }
    }
}
