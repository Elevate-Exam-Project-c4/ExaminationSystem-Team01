namespace exam_system.Features.Identity.Register.DTOs
{
    public sealed record RegisterResponseDto(Guid Id, string Email, string Status);
}