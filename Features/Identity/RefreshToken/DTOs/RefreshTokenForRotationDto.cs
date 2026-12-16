using exam_system.Domain.Enums;

namespace exam_system.Features.Identity.RefreshToken.DTOs
{
    public record RefreshTokenForRotationDto(
        Guid Id,
        Guid UserId,
        DateTime? RevokedAt,
        DateTime ExpiresAt,
        AccountStatus UserStatus,
        bool UserEmailConfirmed);
}