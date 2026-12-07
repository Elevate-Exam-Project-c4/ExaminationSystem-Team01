using System.Security.Cryptography;
using System.Text;

namespace exam_system.Features.Identity.Shared
{
    public static class RefreshTokenHasher
    {
        public static string Hash(string rawToken)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));

            return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }
    }
}