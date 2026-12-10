namespace exam_system.Common.Constants
{
    public static class PasswordResetPolicy
    {
        public static readonly TimeSpan ResendCooldown = TimeSpan.FromSeconds(30);
        public static readonly TimeSpan ResetTokenLifetime = TimeSpan.FromMinutes(15);
    }
}