using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Attempts.StartAttempt.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers;

public sealed class GetQuizQuestionsForAttemptQueryHandler
    : IRequestHandler<GetQuizQuestionsForAttemptQuery, RequestResponse<IReadOnlyList<QuizQuestionSnapshotSourceDto>>>
{
    private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;

    public GetQuizQuestionsForAttemptQueryHandler(IGenericRepository<QuizQuestion> quizQuestionRepository)
    {
        _quizQuestionRepository = quizQuestionRepository;
    }

    public async Task<RequestResponse<IReadOnlyList<QuizQuestionSnapshotSourceDto>>> Handle(
        GetQuizQuestionsForAttemptQuery request,
        CancellationToken cancellationToken)
    {
        var questions = await _quizQuestionRepository.GetAllAsNoTracking()
            .Where(qq => qq.QuizId == request.QuizId)
            .Select(qq => new QuizQuestionSnapshotSourceDto(
                qq.QuestionId,
                qq.Question.Text,
                qq.Question.Explanation,
                qq.Question.QuestionChoices
                    .Select(qc => new QuizQuestionSnapshotChoiceDto(
                        qc.ChoiceId,
                        qc.Choice.Text,
                        qc.IsCorrect))
                    .ToList()))
            .ToListAsync(cancellationToken);

        if (questions.Count == 0)
        {
            return RequestResponse<IReadOnlyList<QuizQuestionSnapshotSourceDto>>.Fail(
                Error.Conflict("Quiz.NoQuestions", "This quiz has no questions configured."));
        }

        return RequestResponse<IReadOnlyList<QuizQuestionSnapshotSourceDto>>.OK(questions);
    }
}
