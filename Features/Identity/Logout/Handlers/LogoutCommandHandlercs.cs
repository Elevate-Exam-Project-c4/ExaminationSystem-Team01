using exam_system.Domain.Entities.Identity;
using exam_system.Features.Identity.Logout.Commands;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.Logout.Handlers
{
    public  class LogoutCommandHandler : IRequestHandler<LogoutCommand, RequestResponse>
    {
        private readonly IGenericRepository<Domain.Entities.Identity.RefreshToken> _refreshTokens;
        private readonly IUnitOfWork _unitOfWork;

        public LogoutCommandHandler(
            IGenericRepository<Domain.Entities.Identity.RefreshToken> refreshTokens,
            IUnitOfWork unitOfWork)
        {
            _refreshTokens = refreshTokens;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.RawRefreshToken))
                return RequestResponse.OK();

            var hash = RefreshTokenHasher.Hash(request.RawRefreshToken);

            var stored = await _refreshTokens.GetAll()
                .FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken);

            if (stored is null || stored.RevokedAt is not null)
                return RequestResponse.OK();

            stored.RevokedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse.OK();
        }
    }
}
