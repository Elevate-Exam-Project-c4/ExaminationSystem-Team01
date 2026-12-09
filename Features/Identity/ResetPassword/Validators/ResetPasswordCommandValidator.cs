using exam_system.Common.Validation;
using exam_system.Features.Identity.ResetPassword.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.ResetPassword.Validators
{
    public  class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordCommandValidator()
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.ResetToken)
                .NotEmpty()
                    .WithErrorCode("Reset.TokenRequired")
                    .WithMessage("Reset token is required.");

            RuleFor(x => x.NewPassword).MustMeetPasswordPolicy();

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty()
                    .WithErrorCode("Reset.ConfirmPasswordRequired")
                    .WithMessage("Please confirm the new password.")
                .Equal(x => x.NewPassword)
                    .WithErrorCode("Reset.PasswordsDoNotMatch")
                    .WithMessage("The new password and its confirmation do not match.");
        }
    }
}
