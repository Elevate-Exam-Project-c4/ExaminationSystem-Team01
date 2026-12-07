using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.DTOs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Orchestrators
{
    public record ReOrderQuizQuestionsOrchestrator(Guid quizId , List<Guid> questionIds , PaginationRequest paginationRequest) : IRequest<RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>>
    {
    }
}
