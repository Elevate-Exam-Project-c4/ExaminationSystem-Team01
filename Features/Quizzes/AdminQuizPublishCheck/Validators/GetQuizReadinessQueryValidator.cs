using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Validators;

public sealed class GetQuizReadinessQueryValidator : AbstractValidator<GetQuizReadinessQuery>
{
    public GetQuizReadinessQueryValidator()
    {
        RuleFor(x => x.QuizId).NotEmpty().WithMessage("QuizId is required.");
    }
}

