using exam_system.Persistence.DataAccess;
using Microsoft.EntityFrameworkCore;
namespace exam_system.Features.Identity.Shared
{
    public static class RefreshSessionRevocation
    {
        public static async Task<int> RevokeAllAsync(
            IGenericRepository<Domain.Entities.Identity.RefreshToken> refreshTokens,
            Guid userId,
            DateTime revokedAt,
            CancellationToken cancellationToken = default)
        {
            var active = await refreshTokens.GetAll()
                .Where(t => t.UserId == userId && t.RevokedAt == null && t.ExpiresAt > revokedAt).ToListAsync(cancellationToken);

            if (active.Count == 0)
                return 0;

            foreach (var token in active)
                token.RevokedAt = revokedAt;

            return active.Count;
        }
    }
}
