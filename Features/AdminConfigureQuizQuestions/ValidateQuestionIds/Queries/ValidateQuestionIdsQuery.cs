using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.AdminConfigureQuizQuestions.ValidateQuestionIds.Queries
{
    public record ValidateQuestionIdsQuery(List<Guid> QuestionIds) : IRequest<RequestResponse<List<Guid>>>;
}
