using exam_system.Features.Attempts.GetStudentActiveAttempt.Query;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Diplomas.GetDiplomaDetail.Queries;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Orchestrators
{
    public record StudentDiplomaDetailOrchestrator(Guid DiplomaId) : IRequest<RequestResponse<DiplomaDetailDto>>
    {
    }

    public class StudentDiplomaDetailOrchestratorHandler : IRequestHandler<StudentDiplomaDetailOrchestrator, RequestResponse<DiplomaDetailDto>>
    {
        private readonly IMediator _mediator;

        public StudentDiplomaDetailOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<RequestResponse<DiplomaDetailDto>> Handle(StudentDiplomaDetailOrchestrator request, CancellationToken cancellationToken)
        {
            if (request.DiplomaId == Guid.Empty)
                return RequestResponse<DiplomaDetailDto>.Fail(Error.Validation("Diploma.Validation", "DiplomaId cannot be empty"));

            
            var active = await _mediator.Send(new GetStudentActiveAttemptQuery(), cancellationToken);
            if (!active.Success)
                return RequestResponse<DiplomaDetailDto>.Fail([.. active.Errors]);

            return await _mediator.Send(new GetDiplomaDetailQuery(request.DiplomaId, active.Data), cancellationToken);
        }
    }
}