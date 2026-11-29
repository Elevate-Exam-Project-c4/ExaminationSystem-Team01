using exam_system.Domain.Entities.Enroll;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Domain.Entities.Identity
{
    public sealed class ApplicationUser : IdentityUser<Guid>
    {
        public string FullName { get; set; } = string.Empty;

        public AccountStatus Status { get; set; } = AccountStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastActivityAt { get; set; }  // last successful login or refresh

        public ICollection<Enrollment> Enrollments { get; set; } = [];
        public ICollection<QuizAttempt> Attempts { get; set; } = [];

        //public ICollection<OtpCode> OtpCodes { get; set; } = []; not now
    }
}