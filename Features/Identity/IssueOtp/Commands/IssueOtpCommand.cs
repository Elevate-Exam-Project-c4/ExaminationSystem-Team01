using exam_system.Common.Interfaces;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.IssueOtp.Commands
{
    public sealed record IssueOtpCommand(string Email, OtpPurpose Purpose): IRequest<RequestResponse<OtpIssueResult>>;
}