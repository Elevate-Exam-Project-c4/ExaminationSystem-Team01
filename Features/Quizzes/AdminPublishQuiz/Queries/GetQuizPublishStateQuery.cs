using exam_system.Features.Quizzes.AdminPublishQuiz.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Queries;

public sealed record GetQuizPublishStateQuery(Guid QuizId) : IRequest<RequestResponse<QuizPublishStateDto>>;
