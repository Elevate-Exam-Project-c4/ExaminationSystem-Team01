using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;
using exam_system.Domain.Enums;
using exam_system.Features.Identity.IssueTokens.Commands;
using exam_system.Features.Identity.IssueTokens.DTOs;
using exam_system.Features.Identity.RefreshToken.Commands;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.RefreshToken.Handlers
{
    public  class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, RequestResponse<IssuedTokensDto>>
    {
        private readonly IGenericRepository<RefreshTokenEntity> _refreshTokens;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;

        public RefreshTokenCommandHandler(
            IGenericRepository<RefreshTokenEntity> refreshTokens,
            IUnitOfWork unitOfWork,
            IMediator mediator)
        {
            _refreshTokens = refreshTokens;
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }

        private static RequestResponse<IssuedTokensDto> InvalidToken() =>
            RequestResponse<IssuedTokensDto>.Fail(
                Error.Unauthorized("Refresh.InvalidToken", "The session has expired. Please log in again."));

        public async Task<RequestResponse<IssuedTokensDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.RawRefreshToken))
                return InvalidToken();

            var now = DateTime.UtcNow;
            var hash = RefreshTokenHasher.Hash(request.RawRefreshToken);

            var stored = await _refreshTokens.GetAll()
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken);

            if (stored is null)
                return InvalidToken();

            //  every active session for this user is killed
            if (stored.RevokedAt is not null)
            {
                await RevokeAllAsync(stored.UserId, now, cancellationToken);
                return InvalidToken();
            }

            if (stored.ExpiresAt <= now)
                return InvalidToken();

            var user = stored.User;

            if (user is null || user.Status != AccountStatus.Active || !user.EmailConfirmed)
                return InvalidToken();

            // Issue + revoke must be one unit: if either half fails the old token stays usable.
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var issued = await _mediator.Send(new IssueTokensCommand(user.Id), cancellationToken);

                if (!issued.Success)
                {
                    if (_unitOfWork.HasActiveTransaction)
                        await _unitOfWork.RollbackAsync(cancellationToken);

                    return InvalidToken();
                }

                stored.RevokedAt = now;
                stored.ReplacedByTokenHash = RefreshTokenHasher.Hash(issued.Data.RefreshToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);

                return issued;
            }
            catch
            {
                if (_unitOfWork.HasActiveTransaction)
                    await _unitOfWork.RollbackAsync(cancellationToken);

                throw;
            }
        }

        private async Task RevokeAllAsync(Guid userId, DateTime now, CancellationToken cancellationToken)
        {
            var active = await _refreshTokens.GetAll()
                .Where(t => t.UserId == userId && t.RevokedAt == null && t.ExpiresAt > now)
                .ToListAsync(cancellationToken);

            if (active.Count == 0)
                return;

            foreach (var token in active)
                token.RevokedAt = now;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
