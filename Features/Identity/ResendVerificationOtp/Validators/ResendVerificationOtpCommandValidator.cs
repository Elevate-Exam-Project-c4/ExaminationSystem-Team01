using exam_system.Common.Validation;
using exam_system.Features.Identity.ResendVerificationOtp.Commands;
using FluentValidation;

namespace exam_system.Features.Identity.ResendVerificationOtp.Validators
{
    public  class ResendVerificationOtpCommandValidator : AbstractValidator<ResendVerificationOtpCommand>
    {
        public ResendVerificationOtpCommandValidator()
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Email).MustBeValidEmail();
        }
    }

}
