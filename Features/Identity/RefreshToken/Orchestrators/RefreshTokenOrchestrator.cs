using exam_system.Domain.Enums;
using exam_system.Features.Identity.IssueTokens.Commands;
using exam_system.Features.Identity.IssueTokens.DTOs;
using exam_system.Features.Identity.RefreshToken.Commands;
using exam_system.Features.Identity.RefreshToken.Queries;
using exam_system.Features.Identity.RevokeAllRefreshSessions.Commands;
using exam_system.Features.Identity.RevokeRefreshToken.Commands;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Identity.RefreshToken.Orchestrators
{
    public class RefreshTokenOrchestrator: IRequestHandler<RefreshTokenCommand, RequestResponse<IssuedTokensDto>>
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;

        public RefreshTokenOrchestrator(IMediator mediator, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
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

            var stored = await _mediator.Send(new GetRefreshTokenForRotationQuery(hash), cancellationToken);

            if (!stored.Success)
                return InvalidToken();

            if (stored.Data.RevokedAt is not null)
            {
                await _mediator.Send(new RevokeAllRefreshSessionsCommand(stored.Data.UserId), cancellationToken);
                return InvalidToken();
            }

            if (stored.Data.ExpiresAt <= now)
                return InvalidToken();

            if (stored.Data.UserStatus != AccountStatus.Active || !stored.Data.UserEmailConfirmed)
                return InvalidToken();

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var issued = await _mediator.Send(
                    new IssueTokensCommand(stored.Data.UserId), cancellationToken);

                if (!issued.Success)
                {
                    if (_unitOfWork.HasActiveTransaction)
                        await _unitOfWork.RollbackAsync(cancellationToken);

                    return InvalidToken();
                }

                var revoked = await _mediator.Send(
                    new RevokeRefreshTokenCommand(
                        stored.Data.Id,
                        now,
                        RefreshTokenHasher.Hash(issued.Data.RefreshToken)),
                    cancellationToken);

                if (!revoked.Success)
                {
                    if (_unitOfWork.HasActiveTransaction)
                        await _unitOfWork.RollbackAsync(cancellationToken);

                    return InvalidToken();
                }

                await _unitOfWork.CommitAsync(cancellationToken);

                return issued;
            }
            catch
            {
                if (_unitOfWork.HasActiveTransaction)
                    await _unitOfWork.RollbackAsync(CancellationToken.None);

                throw;
            }
        }
    }
}
