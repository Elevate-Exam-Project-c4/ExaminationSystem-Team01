using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Choices.GetChoiceById;
using exam_system.Features.Questions.GetQuestionById.Queries;
using exam_system.Features.Questions.IsQuestionLockedService.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Choices.configureQuestionChoice
{
    public class configureQuestionChoiceHandler : IRequestHandler<configureQuestionChoiceOrchestrator, RequestResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<QuestionChoice> _questionChoiceRepository;
        private readonly IMediator _mediator;

        public configureQuestionChoiceHandler(IUnitOfWork unitOfWork, IMediator mediator, IGenericRepository<QuestionChoice> questionChoiceRepository)
        {
            _unitOfWork = unitOfWork;
            _questionChoiceRepository = questionChoiceRepository;
            _mediator = mediator;
        }
        public async Task<RequestResponse> Handle(configureQuestionChoiceOrchestrator request, CancellationToken cancellationToken)
        {
            //check question exists 
            var Question = await _mediator.Send(new GetQuestionByIdQuery(request.QuestionId), cancellationToken);
            if(!Question.Success)
            {
                return RequestResponse.Fail(
                    Error.NotFound(
                        "Question.NotFound",
                        $"Question with ID {request.QuestionId} not found.")
                    );
            }
            //check question is locked
            var isQuestionLockedResponse = await _mediator.Send(new IsQuestionLockedQuery(request.QuestionId), cancellationToken);
            if(isQuestionLockedResponse.Data)
            {
                return RequestResponse.Fail(
                      Error.Conflict("Question.Locked",
                       "Question cannot be modified because it is linked to a published quiz or a quiz that has had attempts."));
            }
            //check if choices exist and are not deleted and duplicate choice text 
            IReadOnlyList<Guid> choiceIds = request.ChoiceIds;
            var choiceTexts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var choiceId in choiceIds)
            {
                var choice = await _mediator.Send(new GetChoiceByIdQuery(choiceId), cancellationToken);
                if (!choice.Success)
                {
                    return RequestResponse.Fail(
                        Error.Validation(
                            "Choice.NotFound",
                            $"Choice with ID {choiceId} not found.",
                            nameof(request.ChoiceIds)));
                }
                if (!choiceTexts.Add(choice.Data.Text.Trim()))
                {
                    return RequestResponse.Fail(
                        Error.Validation(
                            "Question.Choices.DuplicateText",
                            "Duplicate choice text is not allowed.",
                            nameof(request.ChoiceIds)));
                }

            }
            //check duplicate choice ids 
            if (choiceIds.Distinct().Count() != choiceIds.Count)
            {
                return RequestResponse.Fail(
                    Error.Validation(
                        "Question.Choices.DuplicateIds",
                        "Duplicate choice IDs are not allowed.",
                        nameof(request.ChoiceIds)));
            }
            //check correct choice id is in the list of choice ids
            if (request.CorrectChoiceId == Guid.Empty || !request.ChoiceIds.Contains(request.CorrectChoiceId))
            {
                return RequestResponse.Fail(
                            Error.Validation(
                                "Question.Choices.InvalidCorrectChoiceId",
                                "The correct choice must be one of the selected choices.",
                                nameof(request.CorrectChoiceId)));
            }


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
