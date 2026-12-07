using exam_system.Domain.Enums;

namespace exam_system.Features.Quizzes.Shared;
public static class QuizAvailabilityHelper
{
    public static QuizAvailability? Compute(QuizStatus status, DateTime startDateUtc, DateTime endDateUtc, bool hasInProgressAttempts, DateTime utcNow)
    {
        if (status != QuizStatus.Published)
            return null;

        var startUtc = DateTime.SpecifyKind(startDateUtc, DateTimeKind.Utc);
        var endUtc = DateTime.SpecifyKind(endDateUtc, DateTimeKind.Utc);

        if (utcNow < startUtc)
            return QuizAvailability.Upcoming;

        if (utcNow < endUtc)
            return QuizAvailability.Available;

        return hasInProgressAttempts ? QuizAvailability.EntryClosed : QuizAvailability.Finished;
    }
}

