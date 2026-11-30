using exam_system.Common.Interfaces;
using BCryptNet = BCrypt.Net.BCrypt;

namespace exam_system.Infrastructure.Security
{
    public sealed class BCryptPasswordHasher : IPasswordHasher
    {
        private const int WorkFactor = 12;

        public string Hash(string password)
        {
            ArgumentException.ThrowIfNullOrEmpty(password);
            return BCryptNet.HashPassword(password, WorkFactor);
        }

        public bool Verify(string password, string passwordHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(passwordHash))
                return false;

            try
            {
                return BCryptNet.Verify(password, passwordHash);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                return false;
            }
        }
    }
}