using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.ClearQuizQuestions.Commands
{
    public record ClearQuizQuestionsCommand(Guid quizId) : IRequest<RequestResponse<bool>>
    {
    }
}
