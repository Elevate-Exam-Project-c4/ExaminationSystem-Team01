using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.DTOs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Queries
{
    public record GetReOrderQuizQuestionsQuery(Guid QuizId, PaginationRequest paginationRequest) : IRequest<RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>>
    {
    }
}
