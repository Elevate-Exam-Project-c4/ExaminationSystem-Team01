using exam_system.Features.Attempts.GetCurrentAttemptQuestion.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.GetCurrentAttemptQuestion.Orchestrators;

public sealed record GetCurrentAttemptQuestionOrchestrator(Guid AttemptId): IRequest<RequestResponse<AttemptQuestionSnapshotDto>>;
