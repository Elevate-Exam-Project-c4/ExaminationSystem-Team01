using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.Choices.configureQuestionChoice
{
    public record configureQuestionChoiceOrchestrator(Guid QuestionId, IReadOnlyList<Guid> ChoiceIds, Guid CorrectChoiceId) : IRequest<RequestResponse>;
   
}
