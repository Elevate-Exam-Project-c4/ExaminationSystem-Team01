using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminDeleteQuiz.Orchestrators
{
    public record DeleteQuizOrchestrator(Guid id) : IRequest<RequestResponse>;
   
}
