using exam_system.Features.Shared.Results;
using FluentValidation.Results;

namespace exam_system.Features.Quizzes.Shared;

/// <summary>
/// Converts FluentValidation results into the shared RequestResponse Error array.
/// </summary>
public static class ValidationResultExtensions
{
    private static readonly string[] WrapperPrefixes = ["Request.", "Filter."];

    public static Error[] ToValidationErrors(this ValidationResult validationResult)
        => validationResult.Errors
            .Select(failure => Error.Validation(
                code: string.IsNullOrWhiteSpace(failure.ErrorCode) ? "Validation.Error" : failure.ErrorCode,
                description: failure.ErrorMessage,
                field: NormalizeFieldName(failure.PropertyName)))
            .ToArray();

    private static string? NormalizeFieldName(string? propertyName)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
            return null;

        foreach (var prefix in WrapperPrefixes)
        {
            if (propertyName.StartsWith(prefix, StringComparison.Ordinal))
                return propertyName[prefix.Length..];
        }

        return propertyName;
    }
}

