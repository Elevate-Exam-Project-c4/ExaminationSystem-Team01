using exam_system.Domain.Enums;

namespace exam_system.Features.Identity.GetUserById.DTOs
{
    public record ResetPasswordUserDto(Guid Id, AccountStatus Status, bool EmailConfirmed);
}