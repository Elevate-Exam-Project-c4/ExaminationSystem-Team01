using exam_system.Features.Quizzes.AdminUpdateQuiz.DTOs;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;

public record UpdateQuizCommand(Guid QuizId, UpdateQuizDto Request, bool IsSettingsLocked): IRequest<RequestResponse<bool>>;
