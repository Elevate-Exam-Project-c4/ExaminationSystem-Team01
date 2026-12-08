using exam_system.Features.Attempts.StartAttempt.Commands;
using FluentValidation;

namespace exam_system.Features.Attempts.StartAttempt.Validators;

public sealed class StartAttemptCommandValidator : AbstractValidator<StartAttemptCommand>
{
    public StartAttemptCommandValidator()
    {
        RuleFor(x => x.QuizId)
            .NotEmpty()
            .WithMessage("QuizId is required.");
    }
}
