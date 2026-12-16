using Error = exam_system.Features.Shared.Results.Error;

namespace exam_system.Features.AnswerQuestion.Errors
{
    public static class AnswerQuestionErrors
    {
        // 404 - Resource does not exist

        public static readonly Error AttemptNotFound =
            Error.NotFound(
                "AnswerQuestion.AttemptNotFound",
                "The quiz attempt was not found.");

        public static readonly Error QuestionNotFound =
            Error.NotFound(
                "AnswerQuestion.QuestionNotFound",
                "The question was not found in this attempt.");

        // 403 - Access denied

        public static readonly Error AttemptNotOwned =
            Error.Forbidden(
                "AnswerQuestion.AttemptNotOwned",
                "You are not authorized to answer questions in this attempt.");

        // 409 - Resource state conflicts with the requested operation

        public static readonly Error AttemptNotActive =
            Error.Conflict(
                "AnswerQuestion.AttemptNotActive",
                "The attempt is no longer active and cannot accept answers.");

        public static readonly Error DeadlineExpired =
            Error.Conflict(
                "AnswerQuestion.DeadlineExpired",
                "The attempt deadline has expired. The attempt must be finalized.");

        public static readonly Error QuestionNotCurrent =
            Error.Conflict(
                "AnswerQuestion.QuestionNotCurrent",
                "The question is not the current question of this attempt.");

        public static readonly Error StaleQuestionPosition =
            Error.Conflict(
                "AnswerQuestion.StaleQuestionPosition",
                "The question position has changed. Please refresh the current question.");

        public static readonly Error StaleAnswerRevision =
            Error.Conflict(
                "AnswerQuestion.StaleAnswerRevision",
                "The answer revision is outdated. Your answer may have been modified by another request.");

        public static readonly Error AttemptFinalizationInProgress =
            Error.Conflict(
                "AnswerQuestion.AttemptFinalizationInProgress",
                "The attempt is being finalized and cannot accept new answers.");

        // 400 - Invalid input or selection

        public static readonly Error InvalidSelectedChoice =
            Error.Validation(
                "AnswerQuestion.InvalidSelectedChoice",
                "The selected choice does not belong to the question in this attempt.");

        public static readonly Error InvalidQuestionId =
            Error.Validation(
                "AnswerQuestion.InvalidQuestionId",
                "The question ID is invalid.");

        public static readonly Error InvalidAttemptId =
            Error.Validation(
                "AnswerQuestion.InvalidAttemptId",
                "The attempt ID is invalid.");
        public static readonly Error InvalidAnswer =
            Error.Validation(
                "AnswerQuestion.InvalidAnswer",
                "The Answer is invalid.");

        // 409 - Idempotency / duplicate request conflicts

        public static readonly Error IdempotencyConflict =
            Error.Conflict(
                "AnswerQuestion.IdempotencyConflict",
                "The request ID has already been used with different request data.");

        // 500 - Unexpected operation failures

        public static readonly Error SaveAnswerFailed =
            Error.Unexpected(
                "AnswerQuestion.SaveFailed",
                "An unexpected error occurred while saving the answer.");

        public static readonly Error ClearAnswerFailed =
            Error.Unexpected(
                "AnswerQuestion.ClearFailed",
                "An unexpected error occurred while clearing the answer.");

        public static readonly Error TimeoutFinalizationFailed =
            Error.Unexpected(
                "AnswerQuestion.TimeoutFinalizationFailed",
                "Failed to finalize the expired attempt.");

        public static readonly Error ConcurrencyConflict =
            Error.Conflict(
                "AnswerQuestion.ConcurrencyConflict",
                "The answer could not be saved because the attempt was modified concurrently.");

        // 409 - Resource state conflict
        public static readonly Error QuestionAlreadyHasAnswer =
            Error.Conflict(
                "AnswerQuestion.QuestionAlreadyHasAnswer",
                "The question already has a saved answer.");
    }
}