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

            // The shared rules; password reset validates against the same method.
            RuleFor(x => x.Password).MustMeetPasswordPolicy();
        }
    }
}