using exam_system.Features.Attempts.SubmitAttempt.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.SubmitAttempt.Commands
{
      public record SubmitAttemptCommand(Guid AttemptId, Guid? ActingStudentId) : IRequest<RequestResponse<AttemptSubmissionCommandResultDto>>;
}
