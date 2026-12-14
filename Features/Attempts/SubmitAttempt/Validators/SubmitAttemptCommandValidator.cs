using exam_system.Features.Attempts.SubmitAttempt.Commands;
using FluentValidation;

namespace exam_system.Features.Attempts.SubmitAttempt.Validators
{

    public  class SubmitAttemptCommandValidator : AbstractValidator<SubmitAttemptCommand>
    {
        public SubmitAttemptCommandValidator()
        {
            RuleFor(x => x.AttemptId).NotEmpty().WithMessage("AttemptId is required.");
        }
    }
}
