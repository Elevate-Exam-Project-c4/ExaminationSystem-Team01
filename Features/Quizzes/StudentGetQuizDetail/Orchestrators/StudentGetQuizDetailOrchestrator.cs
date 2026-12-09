using exam_system.Features.Quizzes.StudentGetQuizDetail.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.StudentGetQuizDetail.Orchestrators;

public sealed record StudentGetQuizDetailOrchestratorQuery(Guid QuizId) : IRequest<RequestResponse<StudentQuizDetailDto>>;
