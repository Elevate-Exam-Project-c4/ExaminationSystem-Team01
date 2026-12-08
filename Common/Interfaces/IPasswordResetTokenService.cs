namespace exam_system.Common.Interfaces
{
    public  record IssuedPasswordResetToken(string Token, DateTime ExpiresAt);

    public interface IPasswordResetTokenService
    {
        Task<IssuedPasswordResetToken> IssueAsync(string email, Guid userId, CancellationToken cancellationToken = default);

        Task<Guid?> ConsumeAsync(string rawToken, CancellationToken cancellationToken = default);

        Task InvalidateAsync(string email, CancellationToken cancellationToken = default);
    }
}