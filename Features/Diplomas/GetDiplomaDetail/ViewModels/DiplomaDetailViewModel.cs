using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.ViewModels
{
    public class DiplomaDetailViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsEnrolled { get; set; }
        public IReadOnlyList<QuizSummaryViewModel> Quizzes { get; set; } = [];
        public static DiplomaDetailViewModel FromDto(DiplomaDetailDto dto)
        {
            return new DiplomaDetailViewModel
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                IsEnrolled = dto.IsEnrolled,
                Quizzes = dto.Quizzes.Select(QuizSummaryViewModel.FromDto).ToList()
            };
        }
    
    }

    
}

