using exam_system.Features.Quizzes.AdminPublishQuiz.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Validators;

public sealed class PublishQuizOrchestratorCommandValidator : AbstractValidator<PublishQuizOrchestratorCommand>
{
    public PublishQuizOrchestratorCommandValidator()
    {
        RuleFor(x => x.QuizId).NotEmpty().WithMessage("QuizId is required.");
    }
}
