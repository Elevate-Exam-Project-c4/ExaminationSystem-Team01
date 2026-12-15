using exam_system.Features.Attempts.GetCurrentAttemptQuestion.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.GetCurrentAttemptQuestion.Validators;

public sealed class GetCurrentAttemptQuestionOrchestratorValidator: AbstractValidator<GetCurrentAttemptQuestionOrchestrator>
{
    public GetCurrentAttemptQuestionOrchestratorValidator()
    {
        RuleFor(x => x.AttemptId)
            .NotEmpty()
            .WithMessage("AttemptId is required.");
    }
}
