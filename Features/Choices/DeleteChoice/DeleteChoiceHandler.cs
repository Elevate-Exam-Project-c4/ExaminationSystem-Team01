using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Choices.DeleteChoice
{
    public class DeleteChoiceHandler : IRequestHandler<DeleteChoiceCommand, RequestResponse>
    {
        private readonly IGenericRepository<Choice> _choiceRepository;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteChoiceHandler(IGenericRepository<Choice> choiceRepository, IUnitOfWork unitOfWork)
        {
            _choiceRepository = choiceRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<RequestResponse> Handle(DeleteChoiceCommand request, CancellationToken cancellationToken)
        {
            var choice =  await _choiceRepository.GetByIdAsync(request.id, cancellationToken);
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
            _choiceRepository.Delete(choice);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse.OK();

        }
    }
}
