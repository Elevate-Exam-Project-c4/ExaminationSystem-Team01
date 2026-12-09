using exam_system.Common.Validation;
using exam_system.Features.Identity.VerifyPasswordResetOtp.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.VerifyPasswordResetOtp.Validators
{
    public  class VerifyPasswordResetOtpCommandValidator : AbstractValidator<VerifyPasswordResetOtpCommand>
    {
        private const int CodeLength = 6;

        public VerifyPasswordResetOtpCommandValidator()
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
