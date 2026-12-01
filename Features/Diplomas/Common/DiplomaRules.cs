using FluentValidation;

namespace exam_system.Features.Diplomas.Common
{
    public static class DiplomaRules
    {
        public static IRuleBuilderOptions<T, string> ValidateTitle<T>(this IRuleBuilder<T, string> rule)
            => rule
            .NotEmpty().WithMessage("Title is required.")
            .Must(title => string.IsNullOrWhiteSpace(title) || 
            title.Trim().Length is >= 3 and <= 200)
            .WithMessage("Title must be between 3 and 200 characters.")
            .WithErrorCode("Diploma.Invalid");

        public static IRuleBuilderOptions<T, string?> ValidateDescription<T>(this IRuleBuilder<T, string?> rule)
            => rule
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters.")
            .WithErrorCode("Diploma.Invalid");

        public static string? NormalizeDescription(string? description)
        {
            if (string.IsNullOrWhiteSpace(description))
                return null;
            return description.Trim();
        }
    }
}
