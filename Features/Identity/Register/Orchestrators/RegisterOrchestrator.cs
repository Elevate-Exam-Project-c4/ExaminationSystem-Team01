using exam_system.Common.Interfaces;
using exam_system.Domain.Enums;
using exam_system.Features.Identity.CreateUser.Commands;
using exam_system.Features.Identity.IssueOtp.Commands;
using exam_system.Features.Identity.Register.Commands;
using exam_system.Features.Identity.Register.DTOs;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using FluentValidation;
using MediatR;

namespace exam_system.Features.Identity.Register.Orchestrators
{
    public sealed class RegisterOrchestrator: IRequestHandler<RegisterCommand, RequestResponse<RegisterResponseDto>>
    {
        private readonly IMediator _mediator;
        private readonly ILogger<RegisterOrchestrator> _logger;
        private readonly IValidator<RegisterCommand> _validator;

        public RegisterOrchestrator(IMediator mediator, IValidator<RegisterCommand> validator, ILogger<RegisterOrchestrator> logger)
        {
            _mediator = mediator;
            _validator = validator;
            _logger = logger;
        }

        public async Task<RequestResponse<RegisterResponseDto>> Handle( RegisterCommand request, CancellationToken cancellationToken)
        {

            #region Valdation [TODO : Pipeline Behavior ]
            var validation = await _validator.ValidateAsync(request, cancellationToken);
            var failure = validation.Errors.FirstOrDefault();

            if (failure is not null)
                return RequestResponse<RegisterResponseDto>.Fail(
                    Error.Validation(
                        string.IsNullOrWhiteSpace(failure.ErrorCode) ? "Validation.Failed" : failure.ErrorCode,
                        failure.ErrorMessage,
                        char.ToLowerInvariant(failure.PropertyName[0]) + failure.PropertyName[1..])); 
            #endregion


            var created = await _mediator.Send(
                new CreateUserCommand(request.FullName, request.Email, request.Password), cancellationToken);

            if (!created.Success)
                return RequestResponse<RegisterResponseDto>.Fail(created.Errors.ToArray());

            var user = created.Data!;

            var success = RequestResponse<RegisterResponseDto>.OK(
                new RegisterResponseDto(user.UserId, user.Email, AccountStatus.Pending.ToString()));

            var issued = await _mediator.Send(
                new IssueOtpCommand(user.Email, OtpPurpose.EmailVerification), cancellationToken);

            if (!issued.Success)
            {
                _logger.LogWarning("Could not issue a verification code for user {UserId}.", user.UserId);
                return success;
            }

            if (!issued.Data!.Issued)
                return success;

            await VerificationEmailDelivery.TrySendAsync(  _mediator, _logger, user.UserId, user.Email, user.FullName, issued.Data.Code!, cancellationToken);

            return success;
        }
    }
}
