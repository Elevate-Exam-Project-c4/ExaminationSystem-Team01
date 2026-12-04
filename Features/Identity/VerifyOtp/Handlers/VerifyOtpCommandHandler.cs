using exam_system.Common.Interfaces;
using exam_system.Features.Identity.VerifyOtp.Commands;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.VerifyOtp.Handlers
{
    public class VerifyOtpCommandHandler : IRequestHandler<VerifyOtpCommand, RequestResponse<OtpVerificationResult>>
    {
        private readonly IOtpService _otpService;

        public VerifyOtpCommandHandler(IOtpService otpService)
        {
            _otpService = otpService;
        }

        public async Task<RequestResponse<OtpVerificationResult>> Handle(VerifyOtpCommand request, CancellationToken cancellationToken)
        {
            var result = await _otpService.VerifyAsync(request.Email, request.Purpose, request.Code, cancellationToken);

            return RequestResponse<OtpVerificationResult>.OK(result);
        }
    }
}