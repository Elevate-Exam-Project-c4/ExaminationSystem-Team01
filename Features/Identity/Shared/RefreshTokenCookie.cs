namespace exam_system.Features.Identity.Shared
{
    public static class RefreshTokenCookie
    {
        public const string Name = "refreshToken";

        private const string Path = "/api/auth";

        public static void Append(HttpResponse response, string token, DateTime expiresAt)
        {
            response.Cookies.Append(Name, token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = new DateTimeOffset(expiresAt),
                Path = Path,
                IsEssential = true
            });
        }

        public static void Delete(HttpResponse response)
            => response.Cookies.Delete(Name, new CookieOptions
            {
                Path = Path,
                Secure = true,
                SameSite = SameSiteMode.Strict
            });
    }
}
