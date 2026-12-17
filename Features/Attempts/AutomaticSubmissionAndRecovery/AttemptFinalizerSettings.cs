namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery;

public sealed class AttemptFinalizerSettings
{
    public const string SectionName = "AttemptFinalizer";
    public int SweepIntervalSeconds { get; init; }
}
