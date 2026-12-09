using exam_system.Common.Validation;
using exam_system.Features.Identity.ForgotPassword.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.ForgotPassword.Validators
{
    public  class ForgotPasswordCommandValidator : AbstractValidator<ForgotPasswordCommand>
    {
        public ForgotPasswordCommandValidator()
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Email).MustBeValidEmail();
        }
    }
}