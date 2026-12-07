using static System.Runtime.InteropServices.JavaScript.JSType;
using Error = exam_system.Features.Shared.Results.Error;
namespace exam_system.Features.AdminConfigureQuizQuestions.Errors
{
    public static class QuizQuestionErrors
    {
        public static readonly Error QuizNotFound =
            Error.NotFound("Quiz.NotFound", "Quiz was not found.");
        public static readonly Error QuizOrQuestionNotFound =
            Error.NotFound("QuizOrQuestion.NotFound", "Quiz or question was not found.");
        public static readonly Error QuizIsLocked =
            Error.Conflict("Quiz.Locked", "Only a draft quiz with no previous attempts can be modified.");
        public static readonly Error InvalidQuestions =
            Error.Validation("Quiz.InvalidQuestions", "One or more questions do not exist or are deleted.");
        public static readonly Error UnReadyQuestion =
            Error.Conflict("Quiz.UnReadyQuestion", "The Question is in a Draft Or state and cannot be added to a quiz.");
        public static readonly Error DuplicatedQuizQuestion =
            Error.Conflict("Quiz.DuplicatedQuizQuestion", "The Question is already added to the quiz.");
        public static readonly Error InvalidQuestionOrder =
            Error.Validation("Quiz.InvalidQuestionOrder", "The question order is invalid.");
    }
}
