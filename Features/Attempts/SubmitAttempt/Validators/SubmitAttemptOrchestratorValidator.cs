using exam_system.Features.Attempts.SubmitAttempt.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Attempts.SubmitAttempt.Validators
{
  
    public  class SubmitAttemptOrchestratorValidator : AbstractValidator<SubmitAttemptOrchestrator>
    {
        public SubmitAttemptOrchestratorValidator()
        {
            RuleFor(x => x.AttemptId).NotEmpty().WithMessage("AttemptId is required.");
        }
    }
}
