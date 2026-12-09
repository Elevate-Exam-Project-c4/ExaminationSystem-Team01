using exam_system.Features.Identity.RevokeAllRefreshSessions.Commands;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;

namespace exam_system.Features.Identity.RevokeAllRefreshSessions.Handlers
{
    public class RevokeAllRefreshSessionsCommandHandler : IRequestHandler<RevokeAllRefreshSessionsCommand, RequestResponse>
    {
        private readonly IGenericRepository<RefreshTokenEntity> _refreshTokens;
        private readonly IUnitOfWork _unitOfWork;

        public RevokeAllRefreshSessionsCommandHandler( IGenericRepository<RefreshTokenEntity> refreshTokens, IUnitOfWork unitOfWork)
        {
            _refreshTokens = refreshTokens;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse> Handle( RevokeAllRefreshSessionsCommand request, CancellationToken cancellationToken)
        {
            await RefreshSessionRevocation.RevokeAllAsync(_refreshTokens, request.UserId, DateTime.UtcNow, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse.OK();
        }
    }
}