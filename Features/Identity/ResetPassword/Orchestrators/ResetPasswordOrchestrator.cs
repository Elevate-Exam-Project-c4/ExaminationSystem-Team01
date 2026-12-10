using exam_system.Common.Interfaces;
using exam_system.Domain.Enums;
using exam_system.Features.Identity.ChangeUserPassword.Commands;
using exam_system.Features.Identity.ClearLockout.Commands;
using exam_system.Features.Identity.GetUserById.Queries;
using exam_system.Features.Identity.ResetPassword.Commands;
using exam_system.Features.Identity.RevokeAllRefreshSessions.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Identity.ResetPassword.Orchestrators
{

    public class ResetPasswordOrchestrator : IRequestHandler<ResetPasswordCommand, RequestResponse>
    {
        private readonly IMediator _mediator;
        private readonly IPasswordResetTokenService _resetTokens;
        private readonly IUnitOfWork _unitOfWork;

        public ResetPasswordOrchestrator(IMediator mediator, IPasswordResetTokenService resetTokens, IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _resetTokens = resetTokens;
            _unitOfWork = unitOfWork;
        }

        private static RequestResponse InvalidToken() => RequestResponse.Fail(
                Error.Validation(  "Reset.InvalidToken",
                    "This reset token is invalid or has expired. Start again.",
                    "resetToken"));

        public async Task<RequestResponse> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var userId = await _resetTokens.ConsumeAsync(request.ResetToken, cancellationToken);

            if (userId is not { } id)
                return InvalidToken();

            var user = await _mediator.Send(new GetUserByIdQuery(id), cancellationToken);

            if (!user.Success || user.Data.Status != AccountStatus.Active || !user.Data.EmailConfirmed)
                return InvalidToken();

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {

                var unlocked = await _mediator.Send(new ClearLockoutCommand(id), cancellationToken);

                if (!unlocked.Success)
                {
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                    return unlocked;
                }

                var changed = await _mediator.Send(
                    new ChangeUserPasswordCommand(id, request.NewPassword), cancellationToken);

                if (!changed.Success)
                {
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                    return changed;
                }

                var revoked = await _mediator.Send(
                    new RevokeAllRefreshSessionsCommand(id), cancellationToken);

                if (!revoked.Success)
                {
                    await _unitOfWork.RollbackAsync(CancellationToken.None);
                    return revoked;
                }

                await _unitOfWork.CommitAsync(cancellationToken);
            }
            catch
            {
                if (_unitOfWork.HasActiveTransaction)
                    await _unitOfWork.RollbackAsync(CancellationToken.None);

                throw;
            }

            return RequestResponse.OK();
        }
    }
}