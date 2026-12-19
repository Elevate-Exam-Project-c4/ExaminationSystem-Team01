using exam_system.Features.Attempts.GetAttemptHistory.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.GetAttemptHistory.Validators
{
    public class GetAttemptHistoryValidator : AbstractValidator<GetAttemptHistoryOrchestrator>
    {
        public GetAttemptHistoryValidator()
        {
            // Self-contained on purpose. If your repo already has a shared pagination validator, replace these three
            // rules with:  RuleFor(x => x.Pagination).SetValidator(new <ThatValidator>());
            RuleFor(x => x.Pagination.PageNumber).GreaterThanOrEqualTo(1)
                .WithMessage("PageNumber must be at least 1.");

            RuleFor(x => x.Pagination.PageSize).InclusiveBetween(1, 100)
                .WithMessage("PageSize must be between 1 and 100.");

            // The offset (PageNumber - 1) * PageSize must fit in an int; computed in long so the check itself cannot overflow.
            RuleFor(x => x.Pagination)
                .Must(p => ((long)p.PageNumber - 1) * p.PageSize <= int.MaxValue)
                .WithMessage("PageNumber is too large for the requested PageSize.");
        }
    }
}
