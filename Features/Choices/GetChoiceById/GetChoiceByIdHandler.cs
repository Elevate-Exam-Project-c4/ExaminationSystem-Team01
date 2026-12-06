using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Choices.GetChoiceById
{
    public class GetChoiceByIdHandler : IRequestHandler<GetChoiceByIdQuery, RequestResponse<ChoiceByIdDto>>
    {
        private readonly IGenericRepository<Choice> _choiceRepository;
        public GetChoiceByIdHandler(IGenericRepository<Choice> choiceRepository)
        {
            _choiceRepository = choiceRepository;
        }
        public async Task<RequestResponse<ChoiceByIdDto>> Handle(GetChoiceByIdQuery request, CancellationToken cancellationToken)
        {
            var choice = await _choiceRepository.GetByIdAsync(request.Id, cancellationToken);
            if (choice == null)
            {
                return RequestResponse<ChoiceByIdDto>.Fail(
                    Error.NotFound(
                        "Choice.NotFound",
                        $"Choice with ID {request.Id} not found."));
            }
            var choiceDto = new ChoiceByIdDto
            {
                Id = choice.Id,
                Text = choice.Text
            };
            return RequestResponse<ChoiceByIdDto>.OK(choiceDto);
        }
    }
}
