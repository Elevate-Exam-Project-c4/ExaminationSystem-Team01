using MailKit.Security;

namespace exam_system.Infrastructure.Email
{
    public sealed class SmtpSettings
    {
        public const string SectionName = "Smtp";

        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public SecureSocketOptions Security { get; set; } = SecureSocketOptions.StartTls;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FromEmail { get; set; } = string.Empty;
        public string FromName { get; set; } = "Examination System";
        public int TimeoutSeconds { get; set; } = 15;
    }
}