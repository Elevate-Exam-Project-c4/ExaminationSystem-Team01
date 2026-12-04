namespace exam_system.Features.Diplomas.BrowseDiplomas.DTOs
{
    public class StudentBrowseDiplomasDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsEnrolled { get; set; }
        public int PublishedQuizzesCount { get; set; }
        public int AttemptedQuizzesCount { get; set; }
        public int PassedCount { get; set; }
        public int Progress { get; set; }
        public bool IsCompleted => PublishedQuizzesCount > 0 && PassedCount == PublishedQuizzesCount;
    }
}
