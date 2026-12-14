using exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.DTOs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.Queries
{
    public record GetAllQuizQuestionsQuery(Guid quizId , PaginationRequest Pagination) : IRequest<RequestResponse<PaginatedResult<GetAllQuizQuestionsDTO>>>
    {
    }
}
