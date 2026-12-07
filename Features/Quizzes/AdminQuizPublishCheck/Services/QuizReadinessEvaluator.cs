using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOs;
using exam_system.Features.Quizzes.Shared;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Services;

public static class QuizReadinessEvaluator
{

    public static QuizReadinessResultDto Evaluate(Quiz quiz)
    {
        var quizQuestions = quiz.QuizQuestions.ToList();

        var checks = new List<ReadinessCheckItemDto>();
        checks.AddRange(EvaluateSettingsChecks(quiz));
        checks.AddRange(EvaluateQuestionChecks(quizQuestions));
        checks.AddRange(EvaluateChoiceChecks(quizQuestions));

        bool isReady = checks.All(c => c.Passed);
        return new QuizReadinessResultDto(quiz.Id, isReady, checks);
    }

    public static IEnumerable<ReadinessCheckItemDto> EvaluateSettingsChecks(Quiz quiz)
    {
        var trimmedTitle = quiz.Title?.Trim() ?? string.Empty;
        bool titleValid = trimmedTitle.Length is >= QuizSettingsValidatorExtensions.TitleMinLength and <= QuizSettingsValidatorExtensions.TitleMaxLength;
        yield return new ReadinessCheckItemDto(
            Rule: "Quiz.Settings.Title",
            Description: $"Quiz title must be between {QuizSettingsValidatorExtensions.TitleMinLength} and {QuizSettingsValidatorExtensions.TitleMaxLength} characters.",
            Passed: titleValid,
            Details: titleValid ? null : "Quiz title is missing or outside the allowed length.");

        bool datesPresent = quiz.StartDate != default && quiz.EndDate != default;
        var startUtc = QuizSettingsValidatorExtensions.NormalizeToUtc(quiz.StartDate);
        var endUtc = QuizSettingsValidatorExtensions.NormalizeToUtc(quiz.EndDate);
        bool datesValid = datesPresent && endUtc > startUtc;
        yield return new ReadinessCheckItemDto(
            Rule: "Quiz.Settings.Dates",
            Description: "StartDate and EndDate are required, and EndDate must be later than StartDate.",
            Passed: datesValid,
            Details: datesValid ? null : "Quiz dates are missing or EndDate is not later than StartDate.");

        bool durationValid = quiz.DurationMinutes > 0;
        yield return new ReadinessCheckItemDto(
            Rule: "Quiz.Settings.Duration",
            Description: "DurationMinutes must be greater than 0.",
            Passed: durationValid,
            Details: durationValid ? null : $"DurationMinutes is {quiz.DurationMinutes}.");

        bool passScoreValid = quiz.PassScore is >= 0m and <= 100m;
        yield return new ReadinessCheckItemDto(
            Rule: "Quiz.Settings.PassScore",
            Description: "PassScore must be between 0 and 100.",
            Passed: passScoreValid,
            Details: passScoreValid ? null : $"PassScore is {quiz.PassScore}.");

        bool maxAttemptsValid = !quiz.MaxAttempts.HasValue || quiz.MaxAttempts.Value > 0;
        yield return new ReadinessCheckItemDto(
            Rule: "Quiz.Settings.MaxAttempts",
            Description: "MaxAttempts must be greater than 0.",
            Passed: maxAttemptsValid,
            Details: maxAttemptsValid ? null : $"MaxAttempts is {quiz.MaxAttempts}.");
    }

    public static IEnumerable<ReadinessCheckItemDto> EvaluateQuestionChecks(IReadOnlyList<QuizQuestion> quizQuestions)
    {
        bool hasMinimumQuestions = quizQuestions.Count >= 1;
        yield return new ReadinessCheckItemDto(
            Rule: "Quiz.Questions.MinimumCount",
            Description: "Quiz must have at least one active assigned question.",
            Passed: hasMinimumQuestions,
            Details: hasMinimumQuestions ? null : "No active questions are assigned to this quiz.");

        var invalidContentQuestions = quizQuestions.Any(qq => qq.Question is null || qq.Question.IsDeleted || string.IsNullOrWhiteSpace(qq.Question.Text));
        bool questionContentValid = !invalidContentQuestions;
        yield return new ReadinessCheckItemDto(
            Rule: "Quiz.Questions.ValidContent",
            Description: "All assigned questions must be active and have non-empty text.",
            Passed: questionContentValid,
            Details: questionContentValid ? null : $"Invalid or deleted question(s): {string.Join(", ", invalidContentQuestions)}.");

        bool hasInvalidOrDuplicateQuestionPositions = quizQuestions.Any(qq => qq.OrderIndex < 0) || quizQuestions.GroupBy(qq => qq.OrderIndex).Any(g => g.Count() > 1);
        yield return new ReadinessCheckItemDto(
            Rule: "Quiz.Questions.UniquePositions",
            Description: "All assigned questions must have non-negative, unique OrderIndex positions.",
            Passed: !hasInvalidOrDuplicateQuestionPositions,
            Details: !hasInvalidOrDuplicateQuestionPositions ? null : "Duplicate or negative question OrderIndex detected.");
    }

    public static IEnumerable<ReadinessCheckItemDto> EvaluateChoiceChecks(IReadOnlyList<QuizQuestion> quizQuestions)
    {
        var questionChoices = quizQuestions
            .Select(qq => (
                qq.QuestionId,
                Choices: (IReadOnlyList<QuestionChoice>)(qq.Question?.QuestionChoices
                    .Where(qc => !qc.IsDeleted)
                    .ToList() ?? [])))
            .ToList();

        var questionsWithFewerThanTwoChoices = questionChoices
            .Where(x => x.Choices.Count < 2)
            .Select(x => x.QuestionId)
            .ToList();
        bool choicesMinCountValid = questionsWithFewerThanTwoChoices.Count == 0;
        yield return new ReadinessCheckItemDto(
            Rule: "Quiz.Choices.MinimumCount",
            Description: "Each assigned question must have at least two active choices.",
            Passed: choicesMinCountValid,
            Details: choicesMinCountValid
                ? null
                : $"Question(s) with fewer than 2 active choices: {string.Join(", ", questionsWithFewerThanTwoChoices)}.");

        var questionsWithInvalidChoiceContent = questionChoices
            .Where(x => x.Choices.Any(c => c.Choice is null || c.Choice.IsDeleted || string.IsNullOrWhiteSpace(c.Choice.Text)))
            .Select(x => x.QuestionId)
            .ToList();
        bool choiceContentValid = questionsWithInvalidChoiceContent.Count == 0;
        yield return new ReadinessCheckItemDto(
            Rule: "Quiz.Choices.ValidContent",
            Description: "All active choices must reference non-deleted choices with non-empty text.",
            Passed: choiceContentValid,
            Details: choiceContentValid
                ? null
                : $"Question(s) with deleted or empty choice content: {string.Join(", ", questionsWithInvalidChoiceContent)}.");

        var questionsWithDuplicateChoices = questionChoices
            .Where(x =>
                x.Choices.Select(c => c.ChoiceId).Distinct().Count() != x.Choices.Count ||
                x.Choices.Select(c => (c.Choice?.Text ?? string.Empty).Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase).Count() != x.Choices.Count)
            .Select(x => x.QuestionId)
            .ToList();
        bool choicesDistinctValid = questionsWithDuplicateChoices.Count == 0;
        yield return new ReadinessCheckItemDto(
            Rule: "Quiz.Choices.Distinct",
            Description: "Choices within each question must have distinct IDs and distinct text.",
            Passed: choicesDistinctValid,
            Details: choicesDistinctValid
                ? null
                : $"Question(s) with duplicate choice IDs or text: {string.Join(", ", questionsWithDuplicateChoices)}.");

        var questionsWithoutSingleCorrect = questionChoices
            .Where(x => x.Choices.Count(c => c.IsCorrect) != 1)
            .Select(x => x.QuestionId)
            .ToList();
        bool singleCorrectValid = questionsWithoutSingleCorrect.Count == 0;
        yield return new ReadinessCheckItemDto(
            Rule: "Quiz.Choices.SingleCorrectAnswer",
            Description: "Each assigned question must have exactly one correct active choice.",
            Passed: singleCorrectValid,
            Details: singleCorrectValid
                ? null
                : $"Question(s) without exactly one correct choice: {string.Join(", ", questionsWithoutSingleCorrect)}.");

        var questionsWithDuplicateChoicePositions = questionChoices
            .Where(x =>
                x.Choices.Any(c => c.OrderIndex < 0) ||
                x.Choices.GroupBy(c => c.OrderIndex).Any(g => g.Count() > 1))
            .Select(x => x.QuestionId)
            .ToList();
        bool choicePositionsValid = questionsWithDuplicateChoicePositions.Count == 0;
        yield return new ReadinessCheckItemDto(
            Rule: "Quiz.Choices.UniquePositions",
            Description: "All active choices within each question must have non-negative, unique OrderIndex positions.",
            Passed: choicePositionsValid,
            Details: choicePositionsValid
                ? null
                : $"Question(s) with duplicate or negative choice OrderIndex: {string.Join(", ", questionsWithDuplicateChoicePositions)}.");
    }
}
