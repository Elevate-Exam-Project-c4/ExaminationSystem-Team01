namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery
{
    public class AttemptFinalizerSettings
    {
        public const string SectionName = "AttemptFinalizer";

        public int SweepIntervalSeconds { get; init; }

        public int BatchSize { get; init; }

        public int WarnAfterFailures { get; init; }

        public int MaxRetryBackoffMinutes { get; init; }
    }
}