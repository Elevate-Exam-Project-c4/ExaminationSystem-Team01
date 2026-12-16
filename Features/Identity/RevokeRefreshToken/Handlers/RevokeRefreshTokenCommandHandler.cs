using exam_system.Features.Identity.RevokeRefreshToken.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;

namespace exam_system.Features.Identity.RevokeRefreshToken.Handlers
{
    public class RevokeRefreshTokenCommandHandler: IRequestHandler<RevokeRefreshTokenCommand, RequestResponse>
    {
        private readonly IGenericRepository<RefreshTokenEntity> _refreshTokens;
        private readonly IUnitOfWork _unitOfWork;

        public RevokeRefreshTokenCommandHandler( IGenericRepository<RefreshTokenEntity> refreshTokens, IUnitOfWork unitOfWork)
        {
            _refreshTokens = refreshTokens;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse> Handle(RevokeRefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var token = await _refreshTokens.GetAll()
                .FirstOrDefaultAsync(t => t.Id == request.TokenId, cancellationToken);

            if (token is null)
                return RequestResponse.Fail(
                Error.NotFound("RefreshToken.NotFound", "The refresh token was not found."));

            token.RevokedAt = request.RevokedAt;
            token.ReplacedByTokenHash = request.ReplacedByTokenHash;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse.OK();
        }
    }
}
