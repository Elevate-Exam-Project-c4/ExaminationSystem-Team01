using FluentValidation;

namespace exam_system.Features.Quizzes.Shared;

public static class QuizSettingsValidatorExtensions
{
    public const int TitleMinLength = 3;
    public const int TitleMaxLength = 200;
    public const int InstructionsMaxLength = 2000;
    public const decimal DefaultPassScore = 60m;

    private static bool BeValidUtcDateTime(DateTime value)
        => value != default && value.Kind == DateTimeKind.Utc;

    public static DateTime NormalizeToUtc(DateTime value)
        => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };

    public static IRuleBuilderOptions<T, string> ValidQuizTitle<T>(this IRuleBuilder<T,string> ruleBuilder)
        => ruleBuilder.NotEmpty().WithMessage("Title is required.")
                      .Must(title => !string.IsNullOrWhiteSpace(title) && title.Trim().Length is >= TitleMinLength and <= TitleMaxLength)
                                 .WithMessage($"Title must be between {TitleMinLength} and {TitleMaxLength} characters.");

    public static IRuleBuilderOptions<T, DateTime> ValidUtcDateTime<T>(this IRuleBuilder<T,DateTime> ruleBuilder, string fieldName)
        => ruleBuilder.Must(BeValidUtcDateTime).WithMessage($"{fieldName} is required and must be a valid UTC date/time.");

    public static IRuleBuilderOptions<T, int> ValidDurationMinutes<T>(this IRuleBuilder<T,int> ruleBuilder)
        => ruleBuilder.GreaterThan(0).WithMessage("DurationMinutes must be greater than 0.");

    public static IRuleBuilderOptions<T, decimal?> ValidPassScore<T>(this IRuleBuilder<T, decimal?> ruleBuilder)
        => ruleBuilder.InclusiveBetween(0m, 100m).WithMessage("PassScore must be between 0 and 100.");

    public static IRuleBuilderOptions<T, int?> ValidMaxAttempts<T>(this IRuleBuilder<T, int?> ruleBuilder)
        => ruleBuilder.Must(maxAttempts => !maxAttempts.HasValue || maxAttempts.Value > 0)
                        .WithMessage("MaxAttempts must be greater than 0 or null for unlimited attempts.");

    public static IRuleBuilderOptions<T, string?> ValidInstructions<T>(this IRuleBuilder<T, string?> ruleBuilder)
        => ruleBuilder.MaximumLength(InstructionsMaxLength)
                        .WithMessage($"Instructions must not exceed {InstructionsMaxLength} characters.");
}

