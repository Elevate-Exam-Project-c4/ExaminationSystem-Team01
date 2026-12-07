using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Queries;

public sealed record VerifyDiplomaExistsQuery(Guid DiplomaId) : IRequest<RequestResponse>;

