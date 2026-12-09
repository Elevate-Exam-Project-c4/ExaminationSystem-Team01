using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Orchestrators;

public sealed record StartAttemptOrchestratorCommand(Guid QuizId) : IRequest<RequestResponse<StartAttemptResultDto>>;
