using exam_system.Features.Quizzes.AdminGetQuizDetail.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminGetQuizDetail.Queries;

public record GetQuizDetailQuery(Guid QuizId): IRequest<RequestResponse<QuizDetailDto>>;

