namespace exam_system.Features.Identity.IssueTokens.DTOs
{
    public record IssuedTokensDto(
        string AccessToken,            
        DateTime AccessTokenExpiresAt,  
        string RefreshToken,            
        DateTime RefreshTokenExpiresAt, 
        string Role);
}
