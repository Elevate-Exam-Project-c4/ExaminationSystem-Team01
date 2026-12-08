using exam_system.Common.Constants;
using exam_system.Common.Interfaces;
using exam_system.Features.Identity.SendPasswordResetEmail.Commands;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.SendPasswordResetEmail.Handlers
{
    public  class SendPasswordResetEmailCommandHandler : IRequestHandler<SendPasswordResetEmailCommand, RequestResponse>
    {
        private readonly IEmailSender _emailSender;

        public SendPasswordResetEmailCommandHandler(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public async Task<RequestResponse> Handle(SendPasswordResetEmailCommand request, CancellationToken cancellationToken)
        {
            var minutes = (int)OtpPolicy.Lifetime.TotalMinutes;

            var body = $"Hello,\n\n" +
                       $"We received a request to reset the password for your Examination System account.\n\n" +
                       $"Your password reset code is: {request.Code}\n\n" +
                       $"It expires in {minutes} minutes. If you did not ask to reset your password, ignore this email; your password has not changed.";

            await _emailSender.SendAsync(request.Email, "Reset your password", body, cancellationToken);

            return RequestResponse.OK();
        }
    }
}