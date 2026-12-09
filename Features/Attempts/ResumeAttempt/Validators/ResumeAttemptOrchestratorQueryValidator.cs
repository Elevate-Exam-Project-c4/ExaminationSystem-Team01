using exam_system.Features.Attempts.ResumeAttempt.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.ResumeAttempt.Validators;

public sealed class ResumeAttemptOrchestratorQueryValidator : AbstractValidator<ResumeAttemptOrchestratorQuery>
{
    public ResumeAttemptOrchestratorQueryValidator()
    {
        RuleFor(x => x.AttemptId)
            .NotEmpty()
            .WithMessage("AttemptId is required.");
    }
}
