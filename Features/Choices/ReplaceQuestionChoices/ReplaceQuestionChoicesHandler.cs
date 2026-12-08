using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Choices.ReplaceQuestionChoices
{
    public class ReplaceQuestionChoicesHandler : IRequestHandler<ReplaceQuestionChoicesCommand, RequestResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<QuestionChoice> _questionChoiceRepository;
        public ReplaceQuestionChoicesHandler(IUnitOfWork unitOfWork, IGenericRepository<QuestionChoice> questionChoiceRepository)
        {
            _unitOfWork = unitOfWork;
            _questionChoiceRepository = questionChoiceRepository;
        }
        public async Task<RequestResponse> Handle(ReplaceQuestionChoicesCommand request, CancellationToken cancellationToken)
        {
            //check olready existing question choices for the question
            //soft delete old active relationships Attach or Reactivate new in transaction

            //One SaveChanges might work depending on the SQL command ordering,but EF Core doesn't give
            //you a general guarantee that these particular updates will execute in the order you need.
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                // Retrieve all existing relationships
                // Including Soft Deleted records

                var existingChoices = await _questionChoiceRepository
                    .GetAll()
                    .IgnoreQueryFilters()
                    .AsTracking()
                    .Where(qc => qc.QuestionId == request.QuestionId)
                    .ToListAsync(cancellationToken);


                //Soft Delete all active relationships
                foreach (var existing in existingChoices)
                {
                    if (!existing.IsDeleted)
                    {
                        _questionChoiceRepository.Delete(existing);
                    }
                }


                await _unitOfWork.SaveChangesAsync(cancellationToken);


                //Reactivate existing relationships or insert new ones

                for (int index = 0; index < request.ChoiceIds.Count; index++)
                {
                    var choiceId = request.ChoiceIds[index];


                    var existing = existingChoices
                        .FirstOrDefault(qc => qc.ChoiceId == choiceId);

                    if (existing != null)
                    {

                        existing.IsDeleted = false;
                        existing.DeletedAt = null;
                        existing.DeletedBy = null;

                        existing.OrderIndex = index;

                        existing.IsCorrect =
                            choiceId == request.CorrectChoiceId;
                    }
                    else
                    {


                        var questionChoice = new QuestionChoice
                        {
                            QuestionId = request.QuestionId,
                            ChoiceId = choiceId,
                            OrderIndex = index,
                            IsCorrect = choiceId == request.CorrectChoiceId
                        };

                        _questionChoiceRepository.Add(questionChoice);
                    }
                }


                await _unitOfWork.SaveChangesAsync(cancellationToken);


                await _unitOfWork.CommitAsync(cancellationToken);

                return RequestResponse.OK();
            }
            catch
            {
                if (_unitOfWork.HasActiveTransaction)
                {
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                }

                return RequestResponse.Fail(Error.Unexpected(
                   "Question.Choices.SaveFailed",
                   "An unexpected error occurred while configuring question choices."));
            }
        }
    }
}
