using exam_system.Features.Quizzes.StudentGetQuizDetail.Orchestrators;
using FluentValidation;

namespace exam_system.Features.Quizzes.StudentGetQuizDetail.Validators;

public sealed class StudentGetQuizDetailOrchestratorQueryValidator
    : AbstractValidator<StudentGetQuizDetailOrchestratorQuery>
{
    public StudentGetQuizDetailOrchestratorQueryValidator()
    {
        RuleFor(x => x.QuizId)
            .NotEmpty()
            .WithMessage("QuizId is required.");
    }
}
