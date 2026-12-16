
using Error = exam_system.Features.Shared.Results.Error;

namespace exam_system.Features.AdminConfigureQuizQuestions.Errors
{
    public static class QuizQuestionErrors
    {
        // 404 - Resource does not exist
        public static readonly Error QuizNotFound =
            Error.NotFound(
                "Quiz.NotFound",
                "Quiz was not found.");

        // 404 - Resource does not exist
        public static readonly Error QuizOrQuestionNotFound =
            Error.NotFound(
                "QuizOrQuestion.NotFound",
                "Quiz or question was not found.");
        public static readonly Error QuestionNotFound =
                Error.NotFound(
                    "Question.NotFound",
                    "question was not found.");

        // 409 - Resource exists but cannot be modified
        public static readonly Error QuizIsLocked =
            Error.Conflict(
                "Quiz.Locked",
                "Only a draft quiz with no previous attempts can be modified.");

        // 400 - Invalid input or configuration
        public static readonly Error InvalidQuestions =
            Error.Validation(
                "Quiz.InvalidQuestions",
                "One or more selected questions do not exist or are deleted.");

        // 409 - Resource state conflicts with the requested operation
        public static readonly Error UnReadyQuestion =
            Error.Conflict(
                "Quiz.UnReadyQuestion",
                "The question is not ready and cannot be added to a quiz.");

        // 409 - Duplicate relationship
        public static readonly Error DuplicatedQuizQuestion =
            Error.Conflict(
                "Quiz.DuplicatedQuizQuestion",
                "The question is already added to the quiz.");

        // 400 - Invalid input
        public static readonly Error InvalidQuestionOrder =
            Error.Validation(
                "Quiz.InvalidQuestionOrder",
                "The question order is invalid.");

        // 400 - Malformed identifier
        public static readonly Error InvalidQuestionId =
            Error.Validation(
                "Quiz.InvalidQuestionId",
                "The question ID is invalid.");

        // 400 - Malformed identifier
        public static readonly Error InvalidQuizId =
            Error.Validation(
                "Quiz.InvalidQuizId",
                "The quiz ID is invalid.");
        public static readonly Error FailedToReOrderQuestions =
            Error.Unexpected(
                "QuizQuestion.ReOrderFailed",
                "Failed to reorder quiz questions.");
        public static readonly Error ClearQuizQuestionsFailed =
            Error.Unexpected(
                "QuizQuestion.ClearFailed",
                "Failed to clear quiz questions.");
    }
}
