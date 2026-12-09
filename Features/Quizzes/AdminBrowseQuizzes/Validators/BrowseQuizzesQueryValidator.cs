using exam_system.Features.Quizzes.AdminBrowseQuizzes.Queries;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.Validators;

public sealed class BrowseQuizzesQueryValidator : AbstractValidator<BrowseQuizzesQuery>
{
    public BrowseQuizzesQueryValidator()
    {
        RuleFor(x => x.DiplomaId).NotEmpty().WithMessage("DiplomaId is required.");

        When(x => x.Filter is not null, () =>
        {
            RuleFor(x => x.Filter.PageNumber)
                .GreaterThanOrEqualTo(1)
                .WithMessage("PageNumber must be greater than or equal to 1.");

            RuleFor(x => x.Filter)
                .Must(f => (long)(f.PageNumber - 1) * f.PageSize <= int.MaxValue)
                .WithMessage("PageNumber is too large for the requested PageSize.");
        });
    }
}

