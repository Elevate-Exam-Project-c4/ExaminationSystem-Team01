using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;

public record GetQuizReadinessQuery(Guid QuizId) : IRequest<RequestResponse<QuizReadinessResultDto>>;

