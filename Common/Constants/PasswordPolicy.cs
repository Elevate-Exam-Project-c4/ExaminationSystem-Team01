using System.Text;

namespace exam_system.Common.Constants
{
    public class PasswordPolicy
    {
        public const int MinLength = 8;

        public const int MaxBytes = 72;

        public static bool ExceedsMaxBytes(string? password) =>!string.IsNullOrEmpty(password) &&Encoding.UTF8.GetByteCount(password) > MaxBytes;


    }
}
