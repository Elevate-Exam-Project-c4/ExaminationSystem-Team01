using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminUnpublishQuiz.Commands;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUnpublishQuiz.Handlers;

public sealed class FinalizeExpiredQuizAttemptsCommandHandler : IRequestHandler<FinalizeExpiredQuizAttemptsCommand, RequestResponse>
{
    private readonly IGenericRepository<QuizAttempt> _attemptRepository;
    private readonly IUnitOfWork _unitOfWork;

    public FinalizeExpiredQuizAttemptsCommandHandler(
        IGenericRepository<QuizAttempt> attemptRepository,
        IUnitOfWork unitOfWork)
    {
        _attemptRepository = attemptRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse> Handle(FinalizeExpiredQuizAttemptsCommand request, CancellationToken cancellationToken)
    {
        var expiredAttempts = await _attemptRepository.GetAll()
            .AsSplitQuery()
            .Include(a => a.AttemptQuestions)
                .ThenInclude(aq => aq.AttemptQuestionChoices)
            .Include(a => a.AttemptQuestions)
                .ThenInclude(aq => aq.Answer)
            .Where(a => a.QuizId == request.QuizId
                && a.Status == AttemptStatus.InProgress
                && a.Deadline <= request.UtcNow)
            .ToListAsync(cancellationToken);

        if (expiredAttempts.Count == 0)
            return RequestResponse.OK();

        foreach (var attempt in expiredAttempts)
        {
            var (score, passed) = CalculateAttemptResult(attempt);

            attempt.Status = AttemptStatus.TimedOut;
            attempt.SubmittedAt = attempt.Deadline;
            attempt.Score = score;
            attempt.Passed = passed;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return RequestResponse.OK();
    }

    private static (decimal Score, bool Passed) CalculateAttemptResult(QuizAttempt attempt)
    {
        var questions = attempt.AttemptQuestions;
        if (questions.Count == 0)
        {
            return (0m, 0m >= attempt.PassScoreSnapshot);
        }

        var correctCount = 0;

        foreach (var question in questions)
        {
            var answer = question.Answer;
            if (answer is null)
                continue;

            var isCorrect = answer.IsCorrect
                ?? (answer.SelectedChoiceId.HasValue
                    && question.AttemptQuestionChoices.Any(c =>
                        c.ChoiceId == answer.SelectedChoiceId.Value && c.IsCorrect));

            if (answer.IsCorrect is null && answer.SelectedChoiceId.HasValue)
                answer.IsCorrect = isCorrect;

            if (isCorrect)
                correctCount++;
        }

        var score = Math.Round((decimal)correctCount * 100m / questions.Count, 2, MidpointRounding.AwayFromZero);
        var passed = score >= attempt.PassScoreSnapshot;

        return (score, passed);
    }
}
