using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using exam_system.Domain.Entities.ContentManagement;
using MediatR;
using Org.BouncyCastle.Bcpg.OpenPgp;
namespace exam_system.Features.Choices.AdminCreateChoice
{
    public class CreateChoiceHandler : IRequestHandler<CreateChoiceCommand, RequestResponse<Guid>>
    {
        private readonly IGenericRepository<Choice> _choiceRepository;
        private readonly IUnitOfWork _unitOfWork;
        public CreateChoiceHandler(IGenericRepository<Choice> choiceRepository, IUnitOfWork unitOfWork)
        {
            _choiceRepository = choiceRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse<Guid>> Handle(CreateChoiceCommand request, CancellationToken cancellationToken)
        {
            var text = request.text?.Trim();
            if (string.IsNullOrWhiteSpace(text) || text.Length > 500)
                return RequestResponse<Guid>.Fail(Error.Validation(
                    "Choice.Text.Invalid", 
                    "Choice text must contain 1–500 characters.",
                    nameof(request.text)));

            var choice = new Choice { Text = text };
            _choiceRepository.Add(choice);
            await _unitOfWork.SaveChangesAsync();
            return RequestResponse<Guid>.OK(choice.Id);
        }
    }
}
