using System.Text;
using exam_system.Common.Constants;
using exam_system.Common.Validation;
using exam_system.Features.Identity.Register.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.Register.Validators
{
    public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        private const int FullNameMaxLength = 150;

        public RegisterCommandValidator()
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.FullName)
                .NotEmpty()
                    .WithErrorCode("User.FullNameRequired")
                    .WithMessage("Full name is required.")
                .MaximumLength(FullNameMaxLength)
                    .WithErrorCode("User.FullNameTooLong")
                    .WithMessage($"Full name must not exceed {FullNameMaxLength} characters.");

            RuleFor(x => x.Email).MustBeValidEmail();

            RuleFor(x => x.Password)
                .NotEmpty()
                    .WithErrorCode("User.PasswordRequired")
                    .WithMessage("Password is required.")
                .MinimumLength(PasswordPolicy.MinLength)
                    .WithErrorCode("User.PasswordTooShort")
                    .WithMessage($"Password must be at least {PasswordPolicy.MinLength} characters long.")
                .Must(p => Encoding.UTF8.GetByteCount(p) <= PasswordPolicy.MaxBytes)
                    .WithErrorCode("User.PasswordTooLong")
                    .WithMessage($"Password must not exceed {PasswordPolicy.MaxBytes} bytes.")
                .Must(p => p.Any(char.IsUpper))
                    .WithErrorCode("User.PasswordMissingUppercase")
                    .WithMessage("Password must contain at least one uppercase letter.")
                .Must(p => p.Any(char.IsLower))
                    .WithErrorCode("User.PasswordMissingLowercase")
                    .WithMessage("Password must contain at least one lowercase letter.")
                .Must(p => p.Any(char.IsDigit))
                    .WithErrorCode("User.PasswordMissingDigit")
                    .WithMessage("Password must contain at least one digit.")
                .Must(p => p.Any(c => char.IsPunctuation(c) || char.IsSymbol(c)))
                    .WithErrorCode("User.PasswordMissingSpecialCharacter")
                    .WithMessage("Password must contain at least one special character.");
        }
    }
}