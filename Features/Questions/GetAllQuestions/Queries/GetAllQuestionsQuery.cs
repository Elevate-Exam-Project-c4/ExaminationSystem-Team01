using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;
using exam_system.Features.Questions.GetAllQuestions.GetAllQuestionsDTOs;
namespace exam_system.Features.Questions.GetAllQuestions.Queries
{
    public record GetAllQuestionsQuery(PaginationRequest Pagination) :IRequest<RequestResponse<PaginatedResult<GetAllQuestionsDTO>>>
    {
    }
}
