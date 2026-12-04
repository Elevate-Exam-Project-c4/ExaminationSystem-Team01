 using exam_system.Features.Shared.Results;
 using MediatR;

    namespace exam_system.Features.Identity.VerifyEmailOtp.Commands
    {   
    public  record VerifyEmailOtpCommand(string Email, string Code) : IRequest<RequestResponse>;
    }

