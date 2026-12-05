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
            // PageSize is already validated in PaginationRequest
            RuleFor(x => (x.PageIndex * x.PageSize) + x.PageIndex).LessThanOrEqualTo(int.MaxValue).WithMessage("PageIndex * PageSize must be less than or equal to int.MaxValue.");
        }
    }
}
