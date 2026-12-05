namespace exam_system.Features.Identity.Login.DTOs
{
    public  record LoginResponseDto(string AccessToken, DateTime ExpiresAt, string Role);
}
