using static System.Runtime.InteropServices.JavaScript.JSType;
using Error = exam_system.Features.Shared.Results.Error; 
namespace exam_system.Features.Questions
{
    public static class QuestionErrors
    {
        // 404 Not Found
        public static Error NotFound(Guid id) =>
            Error.NotFound(
                code: "Question.NotFound",
                description: $"Question with ID '{id}' was not found.");
        public static Error LockedQuestion(Guid id) =>
            Error.NotFound(
                code: "Question.Locked",
                description: $"Question with ID '{id}' is locked and cannot be accessed.");

        // 400 Validation
        public static Error BodyRequired =>
            Error.Validation(
                code: "Question.BodyRequired",
                description: "Question body is required.",
                field: "Body");

        public static Error BodyTooLong(int maxLength) =>
            Error.Validation(
                code: "Question.BodyTooLong",
                description: $"Question body must not exceed {maxLength} characters.",
                field: "Body");

        public static Error InvalidPoints =>
            Error.Validation(
                code: "Question.InvalidPoints",
                description: "Question points must be greater than zero.",
                field: "Points");

        public static Error InsufficientOptions(int minOptions = 2) =>
            Error.Validation(
                code: "Question.InsufficientOptions",
                description: $"Question must contain at least {minOptions} options.",
                field: "Options");

        public static Error CorrectOptionRequired =>
            Error.Validation(
                code: "Question.CorrectOptionRequired",
                description: "At least one option must be marked as correct.",
                field: "Options");

        // 409 Conflict
        public static Error AlreadyAnswered =>
            Error.Conflict(
                code: "Question.AlreadyAnswered",
                description: "Cannot modify or delete a question that has already been answered by students.");

        public static Error DuplicateQuestion =>
            Error.Conflict(
                code: "Question.DuplicateQuestion",
                description: "A question with the same content already exists in this exam.",
                field: "Body");
        public static readonly Error InvalidStatus =
            Error.Validation(
                "Question.InvalidStatus",
                "The question status is invalid.");
    }
}
