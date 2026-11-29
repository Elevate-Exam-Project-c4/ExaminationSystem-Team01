namespace exam_system.Common.Audit
{
    public static class AuditActors
    {
        // Recorded when no user is signed in: Background jobs (auto-submit, recovery),
        // seeding, startup tasks.
        public const string System = "System";
    }
}
