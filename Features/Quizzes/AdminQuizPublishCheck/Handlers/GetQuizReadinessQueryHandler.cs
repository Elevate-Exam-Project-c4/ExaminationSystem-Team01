using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.DTOs;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Queries;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Services;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminQuizPublishCheck.Handlers;

public sealed class GetQuizReadinessQueryHandler : IRequestHandler<GetQuizReadinessQuery, RequestResponse<QuizReadinessResultDto>>
{
    private readonly IGenericRepository<Quiz> _quizRepository;

    public GetQuizReadinessQueryHandler(IGenericRepository<Quiz> quizRepository)
    {
        _quizRepository = quizRepository;
    }

    public async Task<RequestResponse<QuizReadinessResultDto>> Handle(GetQuizReadinessQuery request, CancellationToken cancellationToken)
    {
        QuizReadinessData? quiz = await _quizRepository.GetAllAsNoTracking()
            .IgnoreQueryFilters()
            .AsSplitQuery()
            .Where(q => q.Id == request.QuizId && !q.IsDeleted && !q.Diploma.IsDeleted)
            .Select(q => new QuizReadinessData(
                q.Id,
                q.Title,
                q.StartDate,
                q.EndDate,
                q.DurationMinutes,
                q.PassScore,
                q.MaxAttempts,
                q.QuizQuestions.Where(qq => !qq.IsDeleted)
                    .Select(qq => new ReadinessQuestionData(
                        qq.QuestionId,
                        qq.OrderIndex,
                        qq.Question.IsDeleted,
                        qq.Question.Text,
                        qq.Question.QuestionChoices.Where(qc => !qc.IsDeleted)
                            .Select(qc => new ReadinessChoiceData(
                                qc.ChoiceId,
                                qc.OrderIndex,
                                qc.IsCorrect,
                                qc.Choice.IsDeleted,
                                qc.Choice.Text))
                            .ToList()))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

        if (quiz is null)
        {
            return RequestResponse<QuizReadinessResultDto>.Fail(
                Error.NotFound("Quiz.NotFound", $"Quiz with id '{request.QuizId}' was not found."));
        }

        var result = QuizReadinessEvaluator.Evaluate(quiz);
        return RequestResponse<QuizReadinessResultDto>.OK(result);
    }
}
