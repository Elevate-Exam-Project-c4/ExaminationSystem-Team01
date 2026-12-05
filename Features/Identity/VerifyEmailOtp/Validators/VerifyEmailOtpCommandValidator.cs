using exam_system.Common.Validation;
using exam_system.Features.Identity.VerifyEmailOtp.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.VerifyEmailOtp.Validators
{
    public class VerifyEmailOtpCommandValidator : AbstractValidator<VerifyEmailOtpCommand>
    {
        private const int CodeLength = 6;

        public VerifyEmailOtpCommandValidator()
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Email).MustBeValidEmail();

            RuleFor(x => x.Code)
                .NotEmpty()
                    .WithErrorCode("Otp.CodeRequired")
                    .WithMessage("Verification code is required.")
                .Must(c => c.Trim().Length == CodeLength && c.Trim().All(char.IsAsciiDigit))
                    .WithErrorCode("Otp.CodeInvalidFormat")
                    .WithMessage($"Verification code must be exactly {CodeLength} digits.");
        }
    }
}