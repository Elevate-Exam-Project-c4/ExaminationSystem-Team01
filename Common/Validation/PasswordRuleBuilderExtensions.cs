using exam_system.Common.Constants;
using FluentValidation;
using System.Text;

namespace exam_system.Common.Validation
{
    public static class PasswordRuleBuilderExtensions
    {
        public static IRuleBuilderOptions<T, string> MustMeetPasswordPolicy<T>(this IRuleBuilder<T, string> rule)
            => rule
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
