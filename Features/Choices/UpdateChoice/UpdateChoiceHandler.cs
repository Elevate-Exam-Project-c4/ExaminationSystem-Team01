using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Choices.UpdateChoice
{
    public class UpdateChoiceHandler : IRequestHandler<UpdateChoiceCommand, RequestResponse>
    {
        private readonly IGenericRepository<Choice> _choiceRepository;
        private readonly IUnitOfWork _unitOfWork;
        public UpdateChoiceHandler(IGenericRepository<Choice> choiceRepository, IUnitOfWork unitOfWork)
        {
            _choiceRepository = choiceRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse> Handle(UpdateChoiceCommand request, CancellationToken cancellationToken)
        {

            
            if (string.IsNullOrWhiteSpace(request.text))
            {
                return RequestResponse.Fail(
                    Error.Validation(
                        "Choice.Text.Required",
                        "Choice text is required.",
                        nameof(request.text)));
            }

            
            var choice = await _choiceRepository.GetByIdAsync(request.id, cancellationToken);

            if (choice is null)
            {
                return RequestResponse.Fail(
                    Error.NotFound(
                        "Choice.NotFound",
                        "Choice was not found."));
            }

            bool isLinked = await _choiceRepository.GetAllAsNoTracking().Where(c => c.Id == request.id).AnyAsync(c => c.QuestionChoices.Any());

            if (isLinked)
            {
                return RequestResponse.Fail(
                    Error.Conflict(
                        "Choice.InUse",
                        "Choice is linked to a question. " +
                        "Create a new choice instead."));
            }
            choice.Text = request.text.Trim();

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse.OK();
        }
    }
}
