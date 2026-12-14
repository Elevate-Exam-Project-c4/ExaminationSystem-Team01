using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Features.AnswerQuestion.Errors;
using exam_system.Features.AnswerQuestion.SaveAttemptAnswer.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.AnswerQuestion.SaveAttemptAnswer.Handlers
{
    public class SaveAttemptAnswerCommandHandler : IRequestHandler<SaveAttemptAnswerCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<AttemptAnswer> _repository;
        private readonly IUnitOfWork _unitOfWork;
        public SaveAttemptAnswerCommandHandler(IGenericRepository<AttemptAnswer> repository , IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<bool>> Handle(SaveAttemptAnswerCommand request, CancellationToken cancellationToken)
        {
            var isExist = await _repository.GetAllAsNoTracking()
                .Where(aa => aa.QuestionId == request.questionId && aa.AttemptId == request.attemptId)
                .FirstOrDefaultAsync(cancellationToken);

            if(isExist is not null)
            {
                return RequestResponse<bool>.Fail(AnswerQuestionErrors.QuestionAlreadyHasAnswer);
            }
            _repository.Add(new AttemptAnswer
            {
                QuestionId = request.questionId,
                AttemptId = request.attemptId,
                SelectedChoiceId = request.selectedChoiceId,
                AnsweredAt = DateTime.Now
            });
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<bool>.OK(true);
        }
    }
}
