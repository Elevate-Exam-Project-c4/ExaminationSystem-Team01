using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Choices.GetChoices
{
    public record GetChoicesQuery(string search, PaginationRequest paginationRequest) : IRequest<RequestResponse<PaginatedResult<ChoiceViewModel>>>;
   
}
