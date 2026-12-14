using exam_system.Domain.Enums;

namespace exam_system.Features.Questions.GetQuestionById.ViewModels
{
    public class GetQuestionByIdViewModel
    {
        public string Context { get; set; }
        public string Explain { get; set; }
        public QuestionStatus Status { get; set; }
    }
}
