using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Queries;

public record GetAttemptStateQuery(Guid AttemptId) : IRequest<RequestResponse<AttemptStateDto>>;