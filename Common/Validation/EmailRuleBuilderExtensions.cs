using System.Net.Mail;
using FluentValidation;

namespace exam_system.Common.Validation
{
    public static class EmailRuleBuilderExtensions
    {
        private const int EmailMaxLength = 256;
        public static IRuleBuilderOptions<T, string> MustBeValidEmail<T>(this IRuleBuilder<T, string> rule)
            => rule
                .NotEmpty()
                    .WithErrorCode("User.EmailRequired")
                    .WithMessage("Email is required.")
                .MaximumLength(EmailMaxLength)
                    .WithErrorCode("User.EmailTooLong")
                    .WithMessage($"Email must not exceed {EmailMaxLength} characters.")
                .EmailAddress()
                    .WithErrorCode("User.EmailInvalid")
                    .WithMessage("Email is not a valid email address.")
                .Must(BeABareEmailAddress)
                    .WithErrorCode("User.EmailInvalid")
                    .WithMessage("Email is not a valid email address.");

        private static bool BeABareEmailAddress(string email)
        {
            var trimmed = email.Trim();
            return MailAddress.TryCreate(trimmed, out var parsed)
                && string.Equals(parsed.Address, trimmed, StringComparison.OrdinalIgnoreCase);
        }
    }
}