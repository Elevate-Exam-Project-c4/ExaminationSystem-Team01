using exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.DTOs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.ReOrderQuizQuestions.Commands
{
    public record ReOrderQuizQuestionsCommand(Guid quizId, List<Guid> questionIds, PaginationRequest paginationRequest) : IRequest<RequestResponse<PaginatedResult<ReOrderedQuizQuestionDTO>>>
    {
    }
}
