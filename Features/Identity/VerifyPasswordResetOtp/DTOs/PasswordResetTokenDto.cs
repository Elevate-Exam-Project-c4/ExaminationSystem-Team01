namespace exam_system.Features.Identity.VerifyPasswordResetOtp.DTOs
{
    public record PasswordResetTokenDto(string ResetToken, DateTime ExpiresAt);

}
