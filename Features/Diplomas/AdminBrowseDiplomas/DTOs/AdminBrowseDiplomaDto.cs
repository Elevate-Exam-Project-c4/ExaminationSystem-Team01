using exam_system.Domain.Entities.ContentManagement;
using System.Linq.Expressions;

namespace exam_system.Features.Diplomas.AdminBrowseDiplomas.DTOs
{
    public class AdminBrowseDiplomaDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int QuizCount { get; set; }
        public int EnrollmentCount { get; set; }

        public static readonly Expression<Func<Diploma, AdminBrowseDiplomaDto>>
            projection = d => new AdminBrowseDiplomaDto
            {
                Id = d.Id,
                Title = d.Title,
                Description = d.Description,
                QuizCount = d.Quizzes.Count,
                EnrollmentCount = d.Enrollments.Count
            };

    }
}
