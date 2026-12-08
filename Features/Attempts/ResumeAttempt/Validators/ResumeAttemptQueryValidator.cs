using exam_system.Features.Attempts.ResumeAttempt.Queries;
using FluentValidation;

namespace exam_system.Features.Attempts.ResumeAttempt.Validators;

public sealed class ResumeAttemptQueryValidator : AbstractValidator<ResumeAttemptQuery>
{
    public ResumeAttemptQueryValidator()
    {
        RuleFor(x => x.AttemptId)
            .NotEmpty()
            .WithMessage("AttemptId is required.");
    }
}
