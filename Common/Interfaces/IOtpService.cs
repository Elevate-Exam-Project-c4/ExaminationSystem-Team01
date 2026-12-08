namespace exam_system.Common.Interfaces
{
    public enum OtpPurpose
    {
        EmailVerification = 1,
        PasswordReset = 2
    }

    public enum OtpVerificationResult
    {
        Valid,
        Invalid,
        NotFound, // expir , used
        Expired, // was issued, but its 10 minutes are gone or it was replaced
        TooManyAttempts //lock untill code expire
    }

    public sealed record OtpIssueResult(string? Code, TimeSpan RetryAfter)  // when make a resend have two way 1=> return new code, 2=> remaining time to can resend
    {
        public bool Issued => Code is not null;

        public static OtpIssueResult WithCode(string code) => new(code, TimeSpan.Zero);

        public static OtpIssueResult AlreadyActive(TimeSpan retryAfter) => new(null, retryAfter);

        public override string ToString() => Issued ? "Issued" : $"AlreadyActive (retry after {RetryAfter})";
    }


    public interface IOtpService
    {
        Task<OtpIssueResult> TryIssueAsync(string email, OtpPurpose purpose, CancellationToken cancellationToken = default);
        Task<OtpIssueResult> TryReissueAsync(string email, OtpPurpose purpose, TimeSpan cooldown, CancellationToken cancellationToken = default);

        Task<OtpVerificationResult> VerifyAsync(string email, OtpPurpose purpose, string code, CancellationToken cancellationToken = default);
        Task InvalidateAsync(string email, OtpPurpose purpose, CancellationToken cancellationToken = default);
    }
}