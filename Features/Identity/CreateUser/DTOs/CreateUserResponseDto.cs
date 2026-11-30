namespace exam_system.Features.Identity.CreateUser.DTOs
{
    public  record CreateUserResponseDto(Guid UserId, string Email, string FullName);
}