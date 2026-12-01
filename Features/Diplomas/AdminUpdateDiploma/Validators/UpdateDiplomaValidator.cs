using exam_system.Features.Diplomas.AdminUpdateDiploma.Commands;
using exam_system.Features.Diplomas.Common;
using FluentValidation;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Validators
{
    public class UpdateDiplomaValidator: AbstractValidator<UpdateDiplomaCommand>
    {
        public UpdateDiplomaValidator()
        {
            RuleFor(x => x.Title).ValidateTitle();
            RuleFor(x => x.Description).ValidateDescription();
        }
    }
}
