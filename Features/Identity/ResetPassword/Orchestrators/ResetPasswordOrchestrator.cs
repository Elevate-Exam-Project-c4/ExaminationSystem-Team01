using RefreshTokenEntity = exam_system.Domain.Entities.Identity.RefreshToken;
using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Enums;
using exam_system.Features.Identity.ClearLockout.Commands;
using exam_system.Features.Identity.ResetPassword.Commands;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Features.Identity.ResetPassword.Orchestrators
{
    public sealed class ResetPasswordOrchestrator : IRequestHandler<ResetPasswordCommand, RequestResponse>
    {
        private readonly IMediator _mediator;
        private readonly IPasswordResetTokenService _resetTokens;
        private readonly IGenericRepository<RefreshTokenEntity> _refreshTokens;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public ResetPasswordOrchestrator(
            IMediator mediator,
            IPasswordResetTokenService resetTokens,
            IGenericRepository<RefreshTokenEntity> refreshTokens,
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager)
        {
            _mediator = mediator;
            _resetTokens = resetTokens;
            _refreshTokens = refreshTokens;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

   
        private static RequestResponse InvalidToken() =>
            RequestResponse.Fail(
                Error.Validation(
                    "Reset.InvalidToken",
                    "This reset token is invalid or has expired. Start again.",
                    "resetToken"));

        public async Task<RequestResponse> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var userId = await _resetTokens.ConsumeAsync(request.ResetToken, cancellationToken);

            if (userId is not { } id)
                return InvalidToken();

            var user = await _userManager.FindByIdAsync(id.ToString());

            if (user is null || user.Status != AccountStatus.Active || !user.EmailConfirmed)
                return InvalidToken();

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var unlocked = await _mediator.Send(new ClearLockoutCommand(user.Id), cancellationToken);

                if (!unlocked.Success)
                {
                    await _unitOfWork.RollbackAsync(cancellationToken);
                    return RequestResponse.Fail(unlocked.Errors.ToArray());
                }

                var removed = await _userManager.RemovePasswordAsync(user);

                if (!removed.Succeeded)
                {
                    await _unitOfWork.RollbackAsync(cancellationToken);
                    return RequestResponse.Fail(Error.Unexpected("Reset.PasswordNotChanged", "Could not change the password."));
                }

                var added = await _userManager.AddPasswordAsync(user, request.NewPassword);

                if (!added.Succeeded)
                {
                    await _unitOfWork.RollbackAsync(cancellationToken);
                    return RequestResponse.Fail(
                        Error.Validation(
                            "Reset.PasswordRejected",
                            added.Errors.First().Description,
                            "newPassword"));
                }

                await RefreshSessionRevocation.RevokeAllAsync(
                    _refreshTokens, user.Id, DateTime.UtcNow, cancellationToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await _unitOfWork.CommitAsync(cancellationToken);
            }
            catch
            {
                if (_unitOfWork.HasActiveTransaction)
                    await _unitOfWork.RollbackAsync(cancellationToken);

                throw;
            }

            return RequestResponse.OK();
        }
    }
}