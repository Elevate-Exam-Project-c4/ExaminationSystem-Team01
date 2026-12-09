﻿using exam_system.Common.Interfaces;
using exam_system.Domain.Enums;
using exam_system.Features.Identity.GetUserForLogin.Queries;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Identity.VerifyOtp.Commands;
using exam_system.Features.Identity.VerifyPasswordResetOtp.Commands;
using exam_system.Features.Identity.VerifyPasswordResetOtp.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Identity.VerifyPasswordResetOtp.Orchestrators
{
    public  class VerifyPasswordResetOtpOrchestrator: IRequestHandler<VerifyPasswordResetOtpCommand, RequestResponse<PasswordResetTokenDto>>
    {
        private readonly IMediator _mediator;
        private readonly IPasswordResetTokenService _resetTokens;

        public VerifyPasswordResetOtpOrchestrator(IMediator mediator, IPasswordResetTokenService resetTokens)
        {
            _mediator = mediator;
            _resetTokens = resetTokens;
        }

      
        private static RequestResponse<PasswordResetTokenDto> InvalidCode() =>RequestResponse<PasswordResetTokenDto>.Fail(Error.Validation("Otp.InvalidCode", "The verification code is incorrect.", "code"));

        public async Task<RequestResponse<PasswordResetTokenDto>> Handle(
            VerifyPasswordResetOtpCommand request, CancellationToken cancellationToken)
        {
            var email = EmailNormalization.Clean(request.Email);
            var code = request.Code.Trim();

            var found = await _mediator.Send(new GetUserForLoginQuery(email), cancellationToken);

            if (!found.Success || found.Data.Status != AccountStatus.Active || !found.Data.EmailConfirmed)
                return InvalidCode();

            var verified = await _mediator.Send(
                new VerifyOtpCommand(email, OtpPurpose.PasswordReset, code), cancellationToken);

            if (!verified.Success)
                return RequestResponse<PasswordResetTokenDto>.Fail(verified.Errors.ToArray());

            switch (verified.Data)
            {
                case OtpVerificationResult.Valid:
                    break;

                case OtpVerificationResult.Expired: return RequestResponse<PasswordResetTokenDto>.Fail(
                        Error.Validation("Otp.Expired", "This code has expired. Request a new code.", "code"));

                case OtpVerificationResult.TooManyAttempts:
                    return RequestResponse<PasswordResetTokenDto>.Fail(
                        Error.TooManyRequests(
                            "Otp.TooManyAttempts",
                            "Too many incorrect attempts. Request a new code."));

                default:
                    return InvalidCode();
            }

            var issued = await _resetTokens.IssueAsync(email, found.Data.Id, cancellationToken);

            return RequestResponse<PasswordResetTokenDto>.OK(
                new PasswordResetTokenDto(issued.Token, issued.ExpiresAt));
        }
    }
}