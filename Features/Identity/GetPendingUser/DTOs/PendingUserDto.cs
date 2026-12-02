using exam_system.Domain.Enums;

namespace exam_system.Features.Identity.GetPendingUser.DTOs
{
    public sealed record PendingUserDto(Guid Id, string FullName, AccountStatus Status);
}