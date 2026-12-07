using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Identity
{
    public class RefreshToken : BaseEntity
    {
        public Guid UserId { get; set; }

        public string TokenHash { get; set; } = "";

        public DateTime ExpiresAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        public string? ReplacedByTokenHash { get; set; }

        public ApplicationUser User { get; set; } = null!;
    }
}
