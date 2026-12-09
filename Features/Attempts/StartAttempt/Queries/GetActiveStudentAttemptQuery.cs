using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Queries;

public sealed record GetActiveStudentAttemptQuery(Guid StudentId) : IRequest<RequestResponse<ActiveAttemptSummaryDto?>>;
