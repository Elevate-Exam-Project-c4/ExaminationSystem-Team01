using exam_system.Features.Quizzes.AdminBrowseQuizzes.DTOs;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Quizzes.AdminBrowseQuizzes.Queries;

public record BrowseQuizzesQuery(Guid DiplomaId, BrowseQuizzesQueryDto Filter): IRequest<RequestResponse<PaginatedResult<QuizListItemDto>>>;

