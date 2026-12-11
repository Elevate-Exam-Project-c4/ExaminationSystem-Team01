using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Questions.CreateQuestion.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Questions.CreateQuestion.Handlers
{
    public class CreateQuestionCommandHandler : IRequestHandler<CreateQuestionCommand , RequestResponse<Guid?>>
    {
        private readonly IGenericRepository<Question> _questionRepository;
        private readonly IUnitOfWork _unitOfWork;
        public CreateQuestionCommandHandler(IGenericRepository<Question> questionRepository, IUnitOfWork unitOfWork)
        {
            _questionRepository = questionRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<Guid?>> Handle(CreateQuestionCommand request , CancellationToken cancellationToken)
        {
            if(request.text == null)
            {
                return RequestResponse<Guid?>.Fail(QuestionErrors.BodyRequired);
            }

            var question = new Question
            {
                Text = request.text,
                Explanation = request.explaination,
                Status = QuestionStatus.Draft
            };
            _questionRepository.Add(question);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<Guid?>.OK(question.Id);
        }
    }
}
