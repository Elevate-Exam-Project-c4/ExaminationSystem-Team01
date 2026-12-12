using exam_system.Domain.Enums;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.common
{
    public static class QuizAvailabilityRules
    {
        // Upcoming before StartDate; Available from StartDate (inclusive) until EndDate (exclusive);
        // after that: Entry Closed while attempts are still running, Finished once all are finalized.
        // Call it only AFTER overdue attempts were finalized, so "active" really means unexpired.
        public static QuizAvailability Derive(DateTime startDate, DateTime endDate, int activeAttemptsCount, DateTime now)
        {
            if (now < startDate)
                return QuizAvailability.Upcoming;

            if (now < endDate)
                return QuizAvailability.Available;

            return activeAttemptsCount > 0 ? QuizAvailability.EntryClosed : QuizAvailability.Finished;
        }

        // null = unlimited. Only FINALIZED attempts are counted.
        public static int? RemainingAttempts(int? maxAttempts, int finalizedAttempts)
            => maxAttempts is null ? null : Math.Max(0, maxAttempts.Value - finalizedAttempts);

        // First matching reason, in the order the story lists them. null = the student may start.
        public static StartBlockReason? GetStartBlockReason(
            QuizAvailability availability, bool isEnrolled, int? remainingAttempts, bool hasOtherActiveAttempt, bool hasOverdueUnresolvedAttempt)
        {
            if (availability == QuizAvailability.Upcoming)
                return StartBlockReason.NotOpen;

            if (availability != QuizAvailability.Available)
                return StartBlockReason.EntryClosed;

            if (!isEnrolled)
                return StartBlockReason.NotEnrolled;

            if (remainingAttempts is 0)
                return StartBlockReason.AttemptsExhausted;

            if(hasOverdueUnresolvedAttempt)
                return StartBlockReason.AttemptAwaitingFinalization;

            if (hasOtherActiveAttempt)
                return StartBlockReason.AnotherActiveAttempt;

            return null;
        }
    }
}
