using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Features.AnswerQuestion.Errors;
using exam_system.Features.AnswerQuestion.SaveAttemptAnswer.Commands;
using exam_system.Features.AnswerQuestion.UpdateAttemptAnswer.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.AnswerQuestion.UpdateAttemptAnswer.Handlers
{
    public class UpdateAttemptAnswerCommandHandler : IRequestHandler<UpdateAttemptAnswerCommand, RequestResponse<bool>>
    {
        private readonly IGenericRepository<AttemptAnswer> _repository;
        private readonly IUnitOfWork _unitOfWork;
        public UpdateAttemptAnswerCommandHandler(IGenericRepository<AttemptAnswer> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse<bool>> Handle(UpdateAttemptAnswerCommand request, CancellationToken cancellationToken)
        {
            var isExist = await _repository.GetAll()
                .Where(aa => aa.QuestionId == request.questionId && aa.AttemptId == request.attemptId)
                .FirstOrDefaultAsync(cancellationToken);

            if (isExist is null)
            {
                return RequestResponse<bool>.Fail(AnswerQuestionErrors.QuestionNotFound);
            }

            isExist.SelectedChoiceId = request.selectedChoiceId == Guid.Empty ? null : request.selectedChoiceId;
            isExist.AnswerRevision++;
            isExist.AnsweredAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<bool>.OK(true);
        }
    }
}
