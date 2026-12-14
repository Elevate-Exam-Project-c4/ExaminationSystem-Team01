using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.Attempts.StartAttempt.Commands;
using exam_system.Features.Attempts.StartAttempt.DTOs;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Attempts.StartAttempt.Handlers;

public sealed class CreateQuizAttemptCommandHandler: IRequestHandler<CreateQuizAttemptCommand, RequestResponse<CreatedAttemptDto>>
{
    private readonly IGenericRepository<QuizAttempt> _attemptRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateQuizAttemptCommandHandler(IGenericRepository<QuizAttempt> attemptRepository, IUnitOfWork unitOfWork)
    {
        _attemptRepository = attemptRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse<CreatedAttemptDto>> Handle(CreateQuizAttemptCommand request, CancellationToken cancellationToken)
    {
        var maxAttemptNumber = await _attemptRepository.GetAllAsNoTracking()
            .Where(a => a.StudentId == request.StudentId && a.QuizId == request.Quiz.Id)
            .Select(a => a.AttemptNumber)
            .DefaultIfEmpty(0)
            .MaxAsync(cancellationToken);

        var startTime = DateTime.UtcNow;
        var deadline = startTime.AddMinutes(request.Quiz.DurationMinutes);

        var attempt = BuildAttemptSnapshot(request.StudentId, request.Quiz, request.Questions, maxAttemptNumber + 1, startTime, deadline);

        _attemptRepository.Add(attempt);

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            var concurrentActive = await _attemptRepository.GetAllAsNoTracking()
                .Where(a => a.StudentId == request.StudentId && a.Status == AttemptStatus.InProgress)
                .Select(a => new { a.Id, a.QuizId, a.Deadline })
                .FirstOrDefaultAsync(cancellationToken);

            if (concurrentActive is not null && concurrentActive.QuizId == request.Quiz.Id)
            {
                return RequestResponse<CreatedAttemptDto>.OK(
                    new CreatedAttemptDto(concurrentActive.Id, concurrentActive.Deadline, IsNewAttempt: false));
            }

            return RequestResponse<CreatedAttemptDto>.Fail(
                Error.Conflict("Attempt.ActiveAttemptExists", "You already have an active attempt."));
        }

        return RequestResponse<CreatedAttemptDto>.OK(
            new CreatedAttemptDto(attempt.Id, attempt.Deadline, IsNewAttempt: true));
    }

    private static QuizAttempt BuildAttemptSnapshot(Guid studentId, PublishedQuizForStartDto quiz, IReadOnlyList<QuizQuestionSnapshotSourceDto> questions,
        int attemptNumber, DateTime startTime, DateTime deadline)
    {
        var attempt = new QuizAttempt
        {
            Id = Guid.NewGuid(),
            StudentId = studentId,
            QuizId = quiz.Id,
            Status = AttemptStatus.InProgress,
            AttemptNumber = attemptNumber,
            StartTime = startTime,
            Deadline = deadline,
            CurrentQuestionIndex = 0,
            NavigationVersion = 1,
            QuizTitleSnapshot = quiz.Title,
            PassScoreSnapshot = quiz.PassScore
        };

        var shuffledQuestions = Shuffle(questions);
        for (var qIndex = 0; qIndex < shuffledQuestions.Count; qIndex++)
        {
            var sourceQuestion = shuffledQuestions[qIndex];
            var attemptQuestion = new AttemptQuestion
            {
                Id = Guid.NewGuid(),
                AttemptId = attempt.Id,
                QuestionId = sourceQuestion.QuestionId,
                Text = sourceQuestion.Text,
                Explanation = sourceQuestion.Explanation,
                OrderIndex = qIndex
            };

            var shuffledChoices = Shuffle(sourceQuestion.Choices);
            for (var cIndex = 0; cIndex < shuffledChoices.Count; cIndex++)
            {
                var sourceChoice = shuffledChoices[cIndex];
                attemptQuestion.AttemptQuestionChoices.Add(new AttemptQuestionChoice
                {
                    Id = Guid.NewGuid(),
                    AttemptId = attempt.Id,
                    QuestionId = sourceQuestion.QuestionId,
                    ChoiceId = sourceChoice.ChoiceId,
                    Text = sourceChoice.Text,
                    IsCorrect = sourceChoice.IsCorrect,
                    OrderIndex = cIndex
                });
            }

            attempt.AttemptQuestions.Add(attemptQuestion);
        }

        return attempt;
    }

    private static List<T> Shuffle<T>(IReadOnlyList<T> source)
    {
        var list = new List<T>(source);
        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = Random.Shared.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }

        return list;
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
        => ex.InnerException is SqlException { Number: 2601 //Duplicate key in unique index
                                                    or 2627 //Violation of UNIQUE constraint or PRIMARY KEY
        };}
