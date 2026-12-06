using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using exam_system.Features.Quizzes.AdminUpdateQuiz.DTOs;
using exam_system.Features.Quizzes.Shared;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Validators;

public sealed class UpdateQuizCommandValidator : AbstractValidator<UpdateQuizCommand>
{
    public UpdateQuizCommandValidator()
    {
        RuleFor(x => x.QuizId).NotEmpty().WithMessage("QuizId is required.");

        RuleFor(x => x.Request).NotNull().WithMessage("Request payload is required.");

        When(x => x.Request is not null, () =>
        {
            RuleFor(x => x.Request.Title).ValidQuizTitle();
            RuleFor(x => x.Request.Instructions).ValidInstructions();
            RuleFor(x => x.Request.StartDate).ValidUtcDateTime(nameof(UpdateQuizDto.StartDate));
            RuleFor(x => x.Request.EndDate).ValidUtcDateTime(nameof(UpdateQuizDto.EndDate));

            RuleFor(x => x.Request)
                .Must(r => QuizSettingsValidatorExtensions.NormalizeToUtc(r.EndDate) > QuizSettingsValidatorExtensions.NormalizeToUtc(r.StartDate))
                .WithMessage("EndDate must be later than StartDate.");

            RuleFor(x => x.Request.DurationMinutes).ValidDurationMinutes();
            RuleFor(x => x.Request.PassScore).ValidPassScore();
            RuleFor(x => x.Request.MaxAttempts).ValidMaxAttempts();
        });
    }
}

