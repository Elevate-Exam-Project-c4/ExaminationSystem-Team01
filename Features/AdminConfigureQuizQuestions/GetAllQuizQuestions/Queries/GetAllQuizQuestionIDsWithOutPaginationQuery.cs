using exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.DTOs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.Queries
{
    public record GetAllQuizQuestionIDsWithOutPaginationQuery(Guid quizId) : IRequest<RequestResponse<IEnumerable<GetAllQuizQuestionsWithOutPaginationDTO>>>
    {
    }
}
