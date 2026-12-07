using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Choices.GetChoiceById;
using exam_system.Features.Choices.ReplaceQuestionChoices;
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
        private readonly IMediator _mediator;

        public configureQuestionChoiceHandler(IUnitOfWork unitOfWork, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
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
            if (!isQuestionLockedResponse.Success)
                return RequestResponse.Fail(isQuestionLockedResponse.Errors.ToArray());

            if (isQuestionLockedResponse.Data)
            {
                return RequestResponse.Fail(
                      Error.Conflict("Question.Locked",
                       "Question cannot be modified because it is linked to a published quiz or a quiz that has had attempts."));
            }
            //check choice ids are not null and at least 2 choices
            IReadOnlyList<Guid> choiceIds = request.ChoiceIds;
            if (request.ChoiceIds is null || request.ChoiceIds.Count < 2)
                return RequestResponse.Fail(Error.Validation(
                    "Question.Choices.MinimumCount", "Select at least two choices.",
                    nameof(request.ChoiceIds)));
            //check if choices exist and are not deleted and duplicate choice text 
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


            return  await _mediator.Send(new ReplaceQuestionChoicesCommand(request.QuestionId, request.ChoiceIds, request.CorrectChoiceId), cancellationToken);


           
        }
    }
}
