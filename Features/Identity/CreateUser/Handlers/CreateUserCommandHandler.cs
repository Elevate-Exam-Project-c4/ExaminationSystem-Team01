using exam_system.Common.Constants;
using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Enums;
using exam_system.Features.Identity.CreateUser.Commands;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Transactions;

public sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, RequestResponse<Guid>>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public CreateUserCommandHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<RequestResponse<Guid>> Handle(CreateUserCommand request, CancellationToken ct)
    {
        var email = EmailNormalization.Clean(request.Email);

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            UserName = email,
            Email = email,
            EmailConfirmed = false,
            Status = AccountStatus.Pending
        };

        using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        var created = await _userManager.CreateAsync(user, request.Password);

        if (!created.Succeeded)
        {
            var isDuplicate = created.Errors.Any(e =>
                e.Code == nameof(IdentityErrorDescriber.DuplicateEmail) ||
                e.Code == nameof(IdentityErrorDescriber.DuplicateUserName));

            if (isDuplicate)
                return RequestResponse<Guid>.Fail(Error.Conflict("User.EmailAlreadyExists", "An account with this email already exists.", "email"));

            var first = created.Errors.First();
            return RequestResponse<Guid>.Fail(Error.Validation(first.Code, first.Description));
        }

        var roleAdded = await _userManager.AddToRoleAsync(user, AppRoles.Student);

        if (!roleAdded.Succeeded)
            return RequestResponse<Guid>.Fail(Error.Unexpected("User.RoleAssignmentFailed", "Could not assign the student role"));

        scope.Complete();

        return RequestResponse<Guid>.OK(user.Id);
    }
}