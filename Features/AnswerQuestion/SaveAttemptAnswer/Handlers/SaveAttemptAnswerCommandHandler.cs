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
        private readonly IGenericRepository<Domain.Entities.Examination_Assessment.AttemptQuestion> _questionRepository;
        public SaveAttemptAnswerCommandHandler(IGenericRepository<AttemptAnswer> repository, IUnitOfWork unitOfWork, IGenericRepository<Domain.Entities.Examination_Assessment.AttemptQuestion> questionRepository)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _questionRepository = questionRepository;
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
            var questionSnapshotId = await _questionRepository.GetAllAsNoTracking()
                .Where(q => q.AttemptId == request.attemptId && q.QuestionId == request.questionId)
                .Select(q => (Guid?)q.Id)
                .FirstOrDefaultAsync(cancellationToken);
            if (!questionSnapshotId.HasValue)
                return RequestResponse<bool>.Fail(AnswerQuestionErrors.QuestionNotFound);
            _repository.Add(new AttemptAnswer
            {
                Id = questionSnapshotId.Value,
                QuestionId = request.questionId,
                AttemptId = request.attemptId,
                SelectedChoiceId = request.selectedChoiceId == Guid.Empty ? null : request.selectedChoiceId,
                AnsweredAt = DateTime.UtcNow,
                AnswerRevision = 1
            });
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<bool>.OK(true);
        }
    }
}
