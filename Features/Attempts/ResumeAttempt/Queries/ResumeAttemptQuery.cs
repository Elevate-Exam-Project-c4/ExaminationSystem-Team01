using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.ResumeAttempt.Queries;

public sealed record ResumeAttemptQuery(
    Guid AttemptId,
    Guid StudentId,
    bool IsAlreadyFinalized = false
) : IRequest<RequestResponse<ResumeAttemptDto>>;
