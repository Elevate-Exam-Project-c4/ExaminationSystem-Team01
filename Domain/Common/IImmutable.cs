namespace exam_system.Domain.Common
{
    /// <summary>
    /// Marker for rows that must never be deleted, hard or soft, once written: the attempt snapshot tables
    /// (AttemptQuestion, AttemptQuestionChoice). Needed because they inherit BaseEntity, which makes them
    /// soft-deletable, so without the marker the interceptor would quietly turn a Delete into a soft delete.
    /// </summary>
    public interface IImmutable
    {
    }
}
