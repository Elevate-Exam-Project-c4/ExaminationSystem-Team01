using exam_system.Domain.Enums;
using exam_system.Features.Identity.CheckPassword.Commands;
using exam_system.Features.Identity.GetUserForLogin.Queries;
using exam_system.Features.Identity.IssueTokens.Commands;
using exam_system.Features.Identity.IssueTokens.DTOs;
using exam_system.Features.Identity.Login.Commands;
using exam_system.Features.Identity.RecordFailedLogin.Commands;
using exam_system.Features.Identity.ResetFailedLogins.Commands;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Identity.UpdateLastActivity.Commands;
using exam_system.Features.Shared.Results;
using FluentValidation;
using MediatR;

namespace exam_system.Features.Identity.Login.Orchestrators
{
    public  class LoginOrchestrator : IRequestHandler<LoginCommand, RequestResponse<IssuedTokensDto>>
    {
        private readonly IMediator _mediator;
        private readonly IValidator<LoginCommand> _validator;

        public LoginOrchestrator(IMediator mediator, IValidator<LoginCommand> validator)
        {
            _mediator = mediator;
            _validator = validator;
        }

        private static RequestResponse<IssuedTokensDto> InvalidCredentials() => RequestResponse<IssuedTokensDto>.Fail(Error.Unauthorized("Login.InvalidCredentials", "Invalid email or password."));

        public async Task<RequestResponse<IssuedTokensDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            #region Validation [TODO : Pipeline Behavior ]
            var validation = await _validator.ValidateAsync(request, cancellationToken);
            var failure = validation.Errors.FirstOrDefault();

            if (failure is not null)
                return RequestResponse<IssuedTokensDto>.Fail(
                    Error.Validation(
                        string.IsNullOrWhiteSpace(failure.ErrorCode) ? "Validation.Failed" : failure.ErrorCode,
                        failure.ErrorMessage,
                        char.ToLowerInvariant(failure.PropertyName[0]) + failure.PropertyName[1..]));
            #endregion

            var email = EmailNormalization.Clean(request.Email);

            var found = await _mediator.Send(new GetUserForLoginQuery(email), cancellationToken);

            if (!found.Success)
                return found.Errors[0].Type == ErrorType.NotFound
                    ? InvalidCredentials()
                    : RequestResponse<IssuedTokensDto>.Fail(found.Errors.ToArray());

            var user = found.Data;
            var isLocked = user.LockoutEnabled && user.LockoutEnd is not null && user.LockoutEnd > DateTimeOffset.UtcNow;

            var checkedPassword = await _mediator.Send(new CheckPasswordCommand(user.Id, request.Password), cancellationToken);

            if (!checkedPassword.Success)
                return checkedPassword.Errors[0].Type == ErrorType.NotFound
                    ? InvalidCredentials()
                    : RequestResponse<IssuedTokensDto>.Fail(checkedPassword.Errors.ToArray());

            if (!checkedPassword.Data)
            {
                if (!isLocked)
                {
                    var recorded = await _mediator.Send(new RecordFailedLoginCommand(user.Id), cancellationToken);

                    if (!recorded.Success && recorded.Errors[0].Type != ErrorType.NotFound)
                        return RequestResponse<IssuedTokensDto>.Fail(recorded.Errors.ToArray());
                }

                return InvalidCredentials();
            }

            if (isLocked)
                return RequestResponse<IssuedTokensDto>.Fail(Error.TooManyRequests("Login.AccountLocked", "Too many failed attempts. The account is locked temporarily, please try again later."));
            if (user.Status == AccountStatus.Pending || !user.EmailConfirmed)
                return RequestResponse<IssuedTokensDto>.Fail(Error.Forbidden("Login.EmailNotVerified", "Please verify your email before logging in."));

            if (user.Status != AccountStatus.Active)
                return RequestResponse<IssuedTokensDto>.Fail(Error.Forbidden("Login.AccountInactive", "This account is not active."));

            var reset = await _mediator.Send(new ResetFailedLoginsCommand(user.Id), cancellationToken);

            if (!reset.Success)
                return RequestResponse<IssuedTokensDto>.Fail(reset.Errors.ToArray());

            var issued = await _mediator.Send(new IssueTokensCommand(user.Id), cancellationToken);

            if (!issued.Success)
                return RequestResponse<IssuedTokensDto>.Fail(issued.Errors.ToArray());

            var touched = await _mediator.Send(new UpdateLastActivityCommand(user.Id), cancellationToken);

            if (!touched.Success)
                return RequestResponse<IssuedTokensDto>.Fail(touched.Errors.ToArray());

            return issued;
        }
    }
}
