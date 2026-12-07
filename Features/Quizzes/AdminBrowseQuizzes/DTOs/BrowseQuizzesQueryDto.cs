using exam_system.Domain.Enums;
using exam_system.Features.Shared;

namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.DTOs;

public class BrowseQuizzesQueryDto : PaginationRequest
{
    public string? Search { get; set; }
    public QuizStatus? Status { get; set; }
}

