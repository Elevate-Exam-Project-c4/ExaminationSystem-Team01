using exam_system.Features.Quizzes.AdminCreateQuiz.DTOs;
using exam_system.Features.Quizzes.AdminCreateQuiz.Orchestrators;
using exam_system.Features.Quizzes.Shared;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Validators;

public sealed class CreateQuizOrchestratorCommandValidator : AbstractValidator<CreateQuizOrchestratorCommand>
{
    public CreateQuizOrchestratorCommandValidator()
    {
        RuleFor(x => x.DiplomaId).NotEmpty().WithMessage("DiplomaId is required.");

        RuleFor(x => x.Request).NotNull().WithMessage("Request payload is required.");

        When(x => x.Request is not null, () =>
        {
            RuleFor(x => x.Request.Title).ValidQuizTitle();
            RuleFor(x => x.Request.Instructions).ValidInstructions();
            RuleFor(x => x.Request.StartDate).ValidUtcDateTime(nameof(CreateQuizDto.StartDate));
            RuleFor(x => x.Request.EndDate).ValidUtcDateTime(nameof(CreateQuizDto.EndDate));

            RuleFor(x => x.Request)
                .Must(r => QuizSettingsValidatorExtensions.NormalizeToUtc(r.EndDate) > QuizSettingsValidatorExtensions.NormalizeToUtc(r.StartDate))
                .WithMessage("EndDate must be later than StartDate.");

            RuleFor(x => x.Request.DurationMinutes).ValidDurationMinutes();
            RuleFor(x => x.Request.PassScore).ValidPassScore();
            RuleFor(x => x.Request.MaxAttempts).ValidMaxAttempts();
        });
    }
}

