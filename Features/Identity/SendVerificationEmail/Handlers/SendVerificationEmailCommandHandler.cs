using exam_system.Common.Constants;
using exam_system.Common.Interfaces;
using exam_system.Features.Identity.SendVerificationEmail.Commands;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.SendVerificationEmail.Handlers
{
    public sealed class SendVerificationEmailCommandHandler : IRequestHandler<SendVerificationEmailCommand, RequestResponse>
    {
        private readonly IEmailSender _emailSender;

        public SendVerificationEmailCommandHandler(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public async Task<RequestResponse> Handle(SendVerificationEmailCommand request, CancellationToken cancellationToken)
        {
            var minutes = (int)OtpPolicy.Lifetime.TotalMinutes;

            var body = $"Hello {request.FullName},\n\n" +
                       $"Your verification code is: {request.Code}\n\n" +
                       $"It expires in {minutes} minutes. If you did not create this account, ignore this email.";

            await _emailSender.SendAsync(request.Email, "Verify your email", body, cancellationToken);

            return RequestResponse.OK();
        }
    }
}