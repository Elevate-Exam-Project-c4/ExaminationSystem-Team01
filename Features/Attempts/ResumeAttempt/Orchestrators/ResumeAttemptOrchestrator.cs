using exam_system.Features.Attempts.ResumeAttempt.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.ResumeAttempt.Orchestrators;

public sealed record ResumeAttemptOrchestratorQuery(Guid AttemptId) : IRequest<RequestResponse<ResumeAttemptDto>>;
