using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminBrowseQuizzes.DTOs;

namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.ViewModels;

public class BrowseQuizzesRequestViewModel
{
    public string? Search { get; set; }
    public QuizStatus? Status { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    public BrowseQuizzesQueryDto ToDto() => new()
    {
        Search = Search,
        Status = Status,
        PageNumber = PageNumber,
        PageSize = PageSize
    };
}

