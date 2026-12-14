using exam_system.Features.AdminConfigureQuizQuestions.GetQuizQuestionById.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.GetQuizQuestionById.Queries
{
    public record GetQuizQuestionByIdQuery(Guid quizId, Guid questionId) : IRequest<RequestResponse<GetQuizQuestionsByIdDTO>>
    {
    }
}
