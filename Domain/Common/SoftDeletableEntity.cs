using exam_system.Common.Interfaces;

namespace exam_system.Domain.Common
{
    public abstract class SoftDeletableEntity: AuditableEntity, ISoftDeletable
    {
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public string? DeletedBy { get; set; } = null!;
    }
}
