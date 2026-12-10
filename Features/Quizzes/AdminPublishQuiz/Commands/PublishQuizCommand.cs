using exam_system.Features.Quizzes.AdminPublishQuiz.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminPublishQuiz.Commands;

public record PublishQuizCommand(Guid QuizId) : IRequest<RequestResponse<PublishQuizCommandResultDto>>;

