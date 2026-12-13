using exam_system.Features.Attempts.ViewCurrentAttemptQuestion.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.ViewCurrentAttemptQuestion.Queries;

public sealed record GetCurrentAttemptQuestionQuery(Guid AttemptId)
    : IRequest<RequestResponse<CurrentAttemptQuestionDto>>;
