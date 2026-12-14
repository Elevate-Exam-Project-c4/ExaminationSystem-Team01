using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Attempts.GetDashboardAttemptStats.DTOs;
using exam_system.Features.Attempts.GetStudentActiveAttempt.Query;
using exam_system.Features.Attempts.GetStudentUnresolvedAttempt.Queries;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Diplomas.GetDiplomaDetail.Queries;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Diplomas.GetDiplomaDetail.Orchestrators
{
    public record StudentDiplomaDetailOrchestrator(Guid DiplomaId): IRequest<RequestResponse<DiplomaDetailDto>>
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

            // Step 1: finalize overdue attempts BEFORE deriving anything, so availability, remaining attempts
            // and the "another active attempt" check all work from final statuses. This is the shared command
            // from EXAM-135 (the same logic as the recovery job: every in-progress attempt past its Deadline,
            // for ALL students, because "Finished" needs every attempt finalized).
            // TODO(EXAM-135):
            // var finalized = await _mediator.Send(new FinalizeOverdueAttemptsCommand(), cancellationToken);
            // if (!finalized.Success)
            //     return RequestResponse<DiplomaDetailDto>.Fail([.. finalized.Errors]);

            // Step 2: the student's current in-progress attempt, if any (also rejects unauthenticated requests).
            var active = await _mediator.Send(new GetStudentUnresolvedAttemptQuery(), cancellationToken);
            if (!active.Success)
                return RequestResponse<DiplomaDetailDto>.Fail([.. active.Errors]);

            // Step 3: the diploma, its published quizzes, availability and start/resume eligibility. 404 if not visible.
            return await _mediator.Send(new GetDiplomaDetailQuery(request.DiplomaId, active.Data), cancellationToken);
        }
    }
}
