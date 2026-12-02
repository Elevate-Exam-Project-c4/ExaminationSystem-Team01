using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Choices.GetChoices
{
    public class GetChoicesHandler : IRequestHandler<GetChoicesQuery, RequestResponse<PaginatedResult<ChoiceDto>>>
    {
        private readonly IGenericRepository<Choice> _choiceRepository;
        public GetChoicesHandler(IGenericRepository<Choice> choiceRepository)
        {
            _choiceRepository = choiceRepository;
        }

        public async Task<RequestResponse<PaginatedResult<ChoiceDto>>> Handle(GetChoicesQuery request, CancellationToken cancellationToken)
        {

            if (request.paginationRequest.PageNumber < 1 ||
                (request.paginationRequest.PageNumber - 1) *
                request.paginationRequest.PageSize > int.MaxValue)
                        {
                            return RequestResponse<PaginatedResult<ChoiceDto>>.Fail(
                                Error.Validation(
                                    "Pagination.InvalidPageNumber",
                                    "Page number is invalid.",
                                    "PageNumber"
                                )
                            );
                         }


            IQueryable<Choice> choices = _choiceRepository.GetAll().AsNoTracking();
            if (!string.IsNullOrWhiteSpace(request.search))
            {
                choices = choices.Where(c => c.Text.Contains(request.search));
            }
            PaginatedResult<ChoiceDto> paginatedResult = await choices.OrderBy(c => c.Text).ThenBy(c => c.Id)
                .Select(c => new ChoiceDto { Id = c.Id, Text = c.Text })
                .ToPagedResultAsync(request.paginationRequest, cancellationToken);
           return RequestResponse<PaginatedResult<ChoiceDto>>.OK(paginatedResult);


        }
    }
}
