using exam_system.Common.Interfaces;
using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Enums;
using exam_system.Features.Identity.CreateUser.Commands;
using exam_system.Features.Identity.CreateUser.DTOs;
using exam_system.Features.Identity.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.Configurations;
using exam_system.Persistence.Context;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Identity.CreateUser.Handlers
{
    public sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, RequestResponse<CreateUserResponseDto>>
    {
        private const int SqlUniqueIndexViolation = 2601;
        private const int SqlUniqueConstraintViolation = 2627;

        private readonly AppDbContext _context;
        private readonly IPasswordHasher _passwordHasher;

        public CreateUserCommandHandler(AppDbContext context, IPasswordHasher passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<RequestResponse<CreateUserResponseDto>> Handle(
            CreateUserCommand request, CancellationToken cancellationToken)
        {
           
            var email = EmailNormalization.Clean(request.Email);
            var normalizedEmail = EmailNormalization.Normalized(request.Email);
            var fullName = request.FullName.Trim();
            var emailTaken = await _context.Users
                .AsNoTracking()
                .AnyAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken);

            if (emailTaken)
                return EmailAlreadyExists();

            var passwordHash = _passwordHasher.Hash(request.Password);

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                FullName = fullName,
                UserName = email,
                NormalizedUserName = normalizedEmail,
                Email = email,
                NormalizedEmail = normalizedEmail,
                EmailConfirmed = false,
                PasswordHash = passwordHash,
                SecurityStamp = Guid.NewGuid().ToString(),
                Status = AccountStatus.Pending
            };

            _context.Users.Add(user);
            _context.UserRoles.Add(new IdentityUserRole<Guid>
            {
                UserId = user.Id,
                RoleId = RoleConfiguration.StudentRoleId
            });

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                return EmailAlreadyExists();
            }

            return RequestResponse<CreateUserResponseDto>.OK(
                new CreateUserResponseDto(user.Id, email, fullName));
        }

        private static RequestResponse<CreateUserResponseDto> EmailAlreadyExists()
            => RequestResponse<CreateUserResponseDto>.Fail(
                Error.Conflict("User.EmailAlreadyExists", "An account with this email already exists.", "email"));

        private static bool IsUniqueViolation(DbUpdateException ex)
            => ex.InnerException is SqlException { Number: SqlUniqueIndexViolation or SqlUniqueConstraintViolation };
    }
}