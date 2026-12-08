namespace exam_system.Common.Constants
{
    public static class OtpPolicy
    {
        public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);
        public static readonly TimeSpan ExpiryGrace = TimeSpan.FromMinutes(10);
        public const int MaxFailedAttempts = 5;
    }
}