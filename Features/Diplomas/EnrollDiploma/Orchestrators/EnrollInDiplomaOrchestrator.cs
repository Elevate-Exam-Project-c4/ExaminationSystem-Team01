using exam_system.Common.Interfaces;
using exam_system.Features.Diplomas.BrowseDiplomas.DTOs;
using exam_system.Features.Diplomas.EnrollDiploma.Commands;
using exam_system.Features.Diplomas.EnrollDiploma.Queries;
using exam_system.Features.Diplomas.GetDiplomaDetail.DTOs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Diplomas.EnrollDiploma.Orchestrators
{
    public record EnrollInDiplomaOrchestrator(Guid DiplomaId): IRequest<RequestResponse<Guid>>
    {
    }

    public class EnrollInDiplomaOrchestratorHandler : IRequestHandler<EnrollInDiplomaOrchestrator, RequestResponse<Guid>>
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUser;

        public EnrollInDiplomaOrchestratorHandler(IMediator mediator, ICurrentUserService currentUserService)
        {
            _mediator = mediator;
            _currentUser = currentUserService;
        }

        public async Task<RequestResponse<Guid>> Handle(EnrollInDiplomaOrchestrator request, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(_currentUser.UserId, out var studentId) || studentId == Guid.Empty)
                return RequestResponse<Guid>.Fail(Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));

            var enrollable = await _mediator.Send(new CheckDiplomaEnrollableQuery(request.DiplomaId), cancellationToken);
            if (!enrollable.Success)
                return RequestResponse<Guid>.Fail(enrollable.Errors.ToArray());

            return await _mediator.Send(new CreateEnrollmentCommand(studentId, request.DiplomaId), cancellationToken);
        }
    }
}
