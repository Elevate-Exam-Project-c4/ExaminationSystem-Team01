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
    public class RegisterOrchestrator : IRequestHandler<RegisterCommand, RequestResponse<RegisterResponseDto>>
    {
        private readonly IMediator _mediator;
        private readonly IValidator<RegisterCommand> _validator;

        public RegisterOrchestrator(IMediator mediator, IValidator<RegisterCommand> validator)
        {
            _mediator = mediator;
            _validator = validator;
        }

        public async Task<RequestResponse<RegisterResponseDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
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

            var created = await _mediator.Send(new CreateUserCommand(request.FullName, request.Email, request.Password), cancellationToken);

            if (!created.Success)
                return RequestResponse<RegisterResponseDto>.Fail(created.Errors.ToArray());

            var userId = created.Data;
            var email = EmailNormalization.Clean(request.Email);
            var fullName = request.FullName.Trim();

            var success = RequestResponse<RegisterResponseDto>.OK(new RegisterResponseDto(userId, email, AccountStatus.Pending.ToString()));

            var issued = await _mediator.Send(new IssueOtpCommand(email, OtpPurpose.EmailVerification), cancellationToken);

            if (!issued.Success)
                return success;

            if (!issued.Data!.Issued)
                return success;

            await VerificationEmailDelivery.TrySendAsync( _mediator, userId, email, fullName, issued.Data.Code!, cancellationToken);

            return success;
        }
    }
}
