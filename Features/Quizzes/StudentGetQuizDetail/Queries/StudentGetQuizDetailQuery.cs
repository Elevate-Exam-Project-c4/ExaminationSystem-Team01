using exam_system.Features.Quizzes.StudentGetQuizDetail.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.StudentGetQuizDetail.Queries;

public sealed record StudentGetQuizDetailQuery(Guid QuizId, Guid StudentId) : IRequest<RequestResponse<StudentQuizDetailDto>>;
