namespace exam_system.Common.Interfaces
{
    public interface ICurrentUserService
    {
        /// <summary>
        /// Id of the authenticated user, or null when nobody is signed in (background jobs, seeding).
        /// Stays nullable on purpose: business code must treat null as "not authenticated",
        /// never as a system user. Only the audit layer substitutes AuditActors.System.
        /// </summary>
        string? UserId { get; }
    }
}
