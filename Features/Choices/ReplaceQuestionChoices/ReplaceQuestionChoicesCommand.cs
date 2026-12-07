using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Choices.ReplaceQuestionChoices
{
    public record ReplaceQuestionChoicesCommand(Guid QuestionId, IReadOnlyList<Guid> ChoiceIds, Guid CorrectChoiceId) : IRequest<RequestResponse>;
    
}
