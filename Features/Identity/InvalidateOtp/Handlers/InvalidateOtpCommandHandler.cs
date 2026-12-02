using exam_system.Common.Interfaces;
using exam_system.Features.Identity.InvalidateOtp.Commands;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.InvalidateOtp.Handlers
{
    public sealed class InvalidateOtpCommandHandler : IRequestHandler<InvalidateOtpCommand, RequestResponse>
    {
        private readonly IOtpService _otpService;

        public InvalidateOtpCommandHandler(IOtpService otpService)
        {
            _otpService = otpService;
        }

        public async Task<RequestResponse> Handle(
            InvalidateOtpCommand request, CancellationToken cancellationToken)
        {
            await _otpService.InvalidateAsync(request.Email, request.Purpose, cancellationToken);

            return RequestResponse.OK();
        }
    }
}