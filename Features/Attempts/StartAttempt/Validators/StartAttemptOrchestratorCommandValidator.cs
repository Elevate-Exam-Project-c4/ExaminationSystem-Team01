using exam_system.Features.Attempts.StartAttempt.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.StartAttempt.Validators;

public sealed class StartAttemptOrchestratorCommandValidator : AbstractValidator<StartAttemptOrchestratorCommand>
{
    public StartAttemptOrchestratorCommandValidator()
    {
        RuleFor(x => x.QuizId)
            .NotEmpty()
            .WithMessage("QuizId is required.");
    }
}
