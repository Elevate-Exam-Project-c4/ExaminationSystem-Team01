namespace exam_system.Features.Identity.Shared
{
    public static class EmailNormalization
    {
        public static string Clean(string email) => email.Trim().ToLowerInvariant();
        public static string Normalized(string email) => Clean(email).ToUpperInvariant();
    }
}