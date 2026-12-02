using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using exam_system.Features.Diplomas.Common;
using FluentValidation;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Validators
{
    public class CreateDiplomaValidator: AbstractValidator<CreateDiplomaCommand>
    {
        public CreateDiplomaValidator()
        {
            RuleFor(d => d.Title).ValidateTitle();
            RuleFor(d => d.Description).ValidateDescription();
        }
    }
}
