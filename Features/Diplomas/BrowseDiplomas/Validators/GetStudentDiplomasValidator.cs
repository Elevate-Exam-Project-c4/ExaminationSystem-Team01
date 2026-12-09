using exam_system.Features.Diplomas.AdminBrowseDiplomas.Queries;
using exam_system.Features.Diplomas.BrowseDiplomas.Queries;
using FluentValidation;

namespace exam_system.Features.Diplomas.BrowseDiplomas.Validators
{
    public class GetStudentDiplomasValidator : AbstractValidator<StudentBrowseDiplomasQuery>
    {
        public GetStudentDiplomasValidator()
        {
            RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("PageSize must be at least 1.");
            RuleFor(x => x)
            .Must(x => ((long)x.PageIndex - 1) * x.PageSize <= int.MaxValue)
            .When(x => x.PageIndex >= 1 && x.PageSize is >= 1 and <= 100)
            .WithMessage("Pagination offset exceeds the supported range.");
        }
    }
}
