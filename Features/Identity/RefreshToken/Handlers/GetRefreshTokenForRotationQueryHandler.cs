using exam_system.Features.Identity.RefreshToken.DTOs;
using exam_system.Features.Identity.RefreshToken.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;

namespace exam_system.Features.Identity.RefreshToken.Handlers
{
    public class GetRefreshTokenForRotationQueryHandler: IRequestHandler<GetRefreshTokenForRotationQuery, RequestResponse<RefreshTokenForRotationDto>>
    {
        private readonly IGenericRepository<RefreshTokenEntity> _refreshTokens;

        public GetRefreshTokenForRotationQueryHandler(IGenericRepository<RefreshTokenEntity> refreshTokens)
        {
            _refreshTokens = refreshTokens;
        }

        public async Task<RequestResponse<RefreshTokenForRotationDto>> Handle(
            GetRefreshTokenForRotationQuery request, CancellationToken cancellationToken)
        {
            // one  round trip with one join and only the columns need
            var token = await _refreshTokens.GetAll()
                .AsNoTracking()
                .Where(t => t.TokenHash == request.TokenHash)
                .Select(t => new RefreshTokenForRotationDto(
                    t.Id,
                    t.UserId,
                    t.RevokedAt,
                    t.ExpiresAt,
                    t.User.Status,
                    t.User.EmailConfirmed))
                .FirstOrDefaultAsync(cancellationToken);

            if (token is null)
                return RequestResponse<RefreshTokenForRotationDto>.Fail( Error.NotFound("RefreshToken.NotFound", "The refresh token was not found."));

            return RequestResponse<RefreshTokenForRotationDto>.OK(token);
        }
    }
}