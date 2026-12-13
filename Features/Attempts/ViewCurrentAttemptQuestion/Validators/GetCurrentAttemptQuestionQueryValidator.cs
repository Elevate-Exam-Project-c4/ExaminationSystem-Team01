using exam_system.Features.Attempts.ViewCurrentAttemptQuestion.Queries;
using FluentValidation;

namespace exam_system.Features.Attempts.ViewCurrentAttemptQuestion.Validators;

public sealed class GetCurrentAttemptQuestionQueryValidator : AbstractValidator<GetCurrentAttemptQuestionQuery>
{
    public GetCurrentAttemptQuestionQueryValidator()
    {
        RuleFor(x => x.AttemptId)
            .NotEmpty()
            .WithMessage("AttemptId is required.");
    }
}
