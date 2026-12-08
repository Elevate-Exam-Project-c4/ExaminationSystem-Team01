using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Commands;

public sealed record StartAttemptCommand(Guid QuizId) : IRequest<RequestResponse<StartAttemptResultDto>>;
