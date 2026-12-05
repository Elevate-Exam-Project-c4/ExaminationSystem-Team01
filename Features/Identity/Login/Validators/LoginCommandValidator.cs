using exam_system.Common.Constants;
using exam_system.Common.Validation;
using exam_system.Features.Identity.Login.Commands;
using FluentValidation;
using System.Text;

namespace exam_system.Features.Identity.Login.Validators
{
    public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Email).MustBeValidEmail();

            RuleFor(x => x.Password)
                .NotEmpty()
                    .WithErrorCode("User.PasswordRequired")
                    .WithMessage("Password is required.")
                .Must(p => Encoding.UTF8.GetByteCount(p) <= PasswordPolicy.MaxBytes)
                    .WithErrorCode("Login.InvalidCredentials")
                    .WithMessage("Invalid email or password.");
        }
    }
}
