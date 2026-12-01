using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using FluentValidation;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.Validators
{
    public class GetDiplomasValidator : AbstractValidator<GetDiplomaAdminQuery>
    {
        public GetDiplomasValidator()
        {
            RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100.");
        }
    }
}
