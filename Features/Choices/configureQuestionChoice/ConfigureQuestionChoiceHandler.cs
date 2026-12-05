using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Choices.GetChoiceById;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Choices.configureQuestionChoice
{
    public class configureQuestionChoiceHandler : IRequestHandler<configureQuestionChoiceOrchestrator, RequestResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
      //  private readonly IGenericRepository<QuestionChoice> _questionChoiceRepository;
        private readonly IMediator _mediator;

        public configureQuestionChoiceHandler(IUnitOfWork unitOfWork, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
           // _questionChoiceRepository = questionChoiceRepository;
            _mediator = mediator;
        }
        public async Task<RequestResponse> Handle(configureQuestionChoiceOrchestrator request, CancellationToken cancellationToken)
        {
           
            IReadOnlyList<Guid> choiceIds = request.ChoiceIds;

            foreach(var choiceId in choiceIds)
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
            }


            if (request.CorrectChoiceId == Guid.Empty || !request.ChoiceIds.Contains(request.CorrectChoiceId))
            {
                return RequestResponse.Fail(
                            Error.Validation(
                                "Question.Choices.InvalidCorrectChoiceId",
                                "The correct choice must be one of the selected choices.",
                                nameof(request.CorrectChoiceId)));
            }
            return RequestResponse.OK();
        }
    }
}
