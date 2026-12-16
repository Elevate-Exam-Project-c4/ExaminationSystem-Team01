using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.Shared.Queries;

public sealed record CheckStudentEnrollmentQuery(Guid StudentId, Guid DiplomaId) : IRequest<RequestResponse<bool>>;
