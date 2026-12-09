using exam_system.Common.Validation;
using exam_system.Features.Identity.ResendPasswordResetOtp.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.ResendPasswordResetOtp.Validators
{
    public  class ResendPasswordResetOtpCommandValidator : AbstractValidator<ResendPasswordResetOtpCommand>
    {
        public ResendPasswordResetOtpCommandValidator()
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Email).MustBeValidEmail();
        }
    }
}
