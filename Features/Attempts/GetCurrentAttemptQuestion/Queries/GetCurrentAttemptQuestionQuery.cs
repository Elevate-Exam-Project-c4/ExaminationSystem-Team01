using exam_system.Features.Attempts.GetCurrentAttemptQuestion.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.GetCurrentAttemptQuestion.Queries;

public sealed record GetCurrentAttemptQuestionQuery(Guid AttemptId): IRequest<RequestResponse<AttemptQuestionSnapshotDto>>;
