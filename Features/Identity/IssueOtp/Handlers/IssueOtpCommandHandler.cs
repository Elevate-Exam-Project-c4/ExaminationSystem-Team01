using exam_system.Common.Interfaces;
using exam_system.Features.Identity.IssueOtp.Commands;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.IssueOtp.Handlers
{
    public  class IssueOtpCommandHandler : IRequestHandler<IssueOtpCommand, RequestResponse<OtpIssueResult>>
    {
        private readonly IOtpService _otpService;

        public IssueOtpCommandHandler(IOtpService otpService)
        {
            _otpService = otpService;
        }

        public async Task<RequestResponse<OtpIssueResult>> Handle(IssueOtpCommand request, CancellationToken cancellationToken)
        {
            var issue = request.ResendCooldown is { } cooldown
                ? await _otpService.TryReissueAsync(request.Email, request.Purpose, cooldown, cancellationToken)
                : await _otpService.TryIssueAsync(request.Email, request.Purpose, cancellationToken);

            return RequestResponse<OtpIssueResult>.OK(issue);
        }
    }
}