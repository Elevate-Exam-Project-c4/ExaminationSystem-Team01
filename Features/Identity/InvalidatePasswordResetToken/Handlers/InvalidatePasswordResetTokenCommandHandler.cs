using exam_system.Common.Interfaces;
using exam_system.Features.Identity.InvalidatePasswordResetToken.Commands;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.InvalidatePasswordResetToken.Handlers
{
    public  class InvalidatePasswordResetTokenCommandHandler : IRequestHandler<InvalidatePasswordResetTokenCommand, RequestResponse>
    {
        private readonly IPasswordResetTokenService _resetTokens;

        public InvalidatePasswordResetTokenCommandHandler(IPasswordResetTokenService resetTokens)
        {
            _resetTokens = resetTokens;
        }

        public async Task<RequestResponse> Handle(InvalidatePasswordResetTokenCommand request, CancellationToken cancellationToken)
        {
            await _resetTokens.InvalidateAsync(request.Email, cancellationToken);

            return RequestResponse.OK();
        }
    }
}