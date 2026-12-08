using exam_system.Domain.Enums;

namespace exam_system.Features.Questions.GetQuestionById.DTOs
{
    public class GetQuestionByIdDTO
    {
        public string Context { get; set; } = string.Empty;
        public string Explain { get; set; } = string.Empty;
        public QuestionStatus Status { get; set; }
    }
}
