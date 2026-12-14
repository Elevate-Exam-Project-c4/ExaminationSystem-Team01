using exam_system.Domain.Enums;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;

public record AttemptStateDto(Guid AttemptId, AttemptStatus Status, DateTime Deadline);

public record GetAttemptStateQuery(Guid AttemptId) : IRequest<RequestResponse<AttemptStateDto>>;
