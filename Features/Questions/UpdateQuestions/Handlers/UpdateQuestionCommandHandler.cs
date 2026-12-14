using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Questions.UpdateQuestions.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Questions.UpdateQuestions.Handlers
{
    public class UpdateQuestionCommandHandler : IRequestHandler<UpdateQuestionCommand , RequestResponse<Guid>>
    {
        private readonly IGenericRepository<Question> _questionRepository;
        private readonly IUnitOfWork _unitOfWork;
        public UpdateQuestionCommandHandler(IGenericRepository<Question> questionRepository, IUnitOfWork unitOfWork)
        {
            _questionRepository = questionRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<Guid>> Handle(UpdateQuestionCommand request, CancellationToken cancellationToken)
        {
            var question = await _questionRepository.GetByIdAsync(request.Id, cancellationToken);
            if (question == null)
            {
                return RequestResponse<Guid>.Fail(QuestionErrors.NotFound(request.Id));
            }
            //if(await _questionRepository.IsQuestionLocked(request.Id))
            //{
            //    return RequestResponse<Guid>.Fail(QuestionErrors.LockedQuestion(request.Id));
            //}
            if (string.IsNullOrEmpty(request.Text))
            {
                return RequestResponse<Guid>.Fail(QuestionErrors.BodyRequired);
            }
            if (!Enum.IsDefined(request.Status))
            {
                return RequestResponse<Guid>.Fail(
                    QuestionErrors.InvalidStatus);
            }
            question.Text = request.Text;
            question.Explanation = request.Explanation;
            question.Status = request.Status;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<Guid>.OK(question.Id);
        }
    }
}
