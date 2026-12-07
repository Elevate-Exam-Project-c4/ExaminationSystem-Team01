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
        Quiz? quiz = await _quizRepository.GetAllAsNoTracking().IgnoreQueryFilters().AsSplitQuery()
            .Where(q => q.Id == request.QuizId && !q.IsDeleted && !q.Diploma.IsDeleted)
            .Select(q => new Quiz
            {
                Id = q.Id,
                Title = q.Title,
                StartDate = q.StartDate,
                EndDate = q.EndDate,
                DurationMinutes = q.DurationMinutes,
                PassScore = q.PassScore,
                MaxAttempts = q.MaxAttempts,
                QuizQuestions = q.QuizQuestions.Where(qq => !qq.IsDeleted)
                    .Select(qq => new QuizQuestion
                    {
                        QuestionId = qq.QuestionId,
                        OrderIndex = qq.OrderIndex,
                        Question = new Question
                        {
                            Id = qq.Question.Id,
                            IsDeleted = qq.Question.IsDeleted,
                            Text = qq.Question.Text,
                            QuestionChoices = qq.Question.QuestionChoices.Where(qc => !qc.IsDeleted)
                                .Select(qc => new QuestionChoice
                                {
                                    ChoiceId = qc.ChoiceId,
                                    OrderIndex = qc.OrderIndex,
                                    IsCorrect = qc.IsCorrect,
                                    Choice = new Choice
                                    {
                                        Id = qc.Choice.Id,
                                        IsDeleted = qc.Choice.IsDeleted,
                                        Text = qc.Choice.Text
                                    }
                                }).ToList()
                        }
                    }).ToList()
            })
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
