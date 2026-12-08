using exam_system.Common.Interfaces;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.IssueOtp.Commands
{
   
    public  record IssueOtpCommand(string Email, OtpPurpose Purpose, TimeSpan? ResendCooldown = null) : IRequest<RequestResponse<OtpIssueResult>>;
}