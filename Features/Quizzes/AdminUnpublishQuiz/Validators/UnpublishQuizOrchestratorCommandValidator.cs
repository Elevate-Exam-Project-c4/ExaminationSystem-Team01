using exam_system.Features.Quizzes.AdminUnpublishQuiz.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Validators;

public sealed class UnpublishQuizOrchestratorCommandValidator : AbstractValidator<UnpublishQuizOrchestratorCommand>
{
    public UnpublishQuizOrchestratorCommandValidator()
    {
        RuleFor(x => x.QuizId).NotEmpty().WithMessage("QuizId is required.");
    }
}
