using exam_system.Features.Questions.GetQuestionById.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Questions.GetQuestionById.Queries
{
    public record GetQuestionByIdQuery(Guid Id) : IRequest<RequestResponse<GetQuestionByIdDTO>>
    {
    }
}
