using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Attempts.StartAttempt.Queries;

public sealed record GetQuizQuestionsForAttemptQuery(Guid QuizId)
    : IRequest<RequestResponse<IReadOnlyList<QuizQuestionSnapshotSourceDto>>>;
