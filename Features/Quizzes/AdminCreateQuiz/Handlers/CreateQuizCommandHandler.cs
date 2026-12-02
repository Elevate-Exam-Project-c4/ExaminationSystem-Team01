using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Enums;
using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using exam_system.Features.Quizzes.AdminCreateQuiz.DTOs;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Handlers;
public sealed class CreateQuizCommandHandler: IRequestHandler<CreateQuizCommand, RequestResponse<Guid>>
{
    private readonly IGenericRepository<Quiz> _quizRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateQuizCommandHandler(IGenericRepository<Quiz> quizRepository,IUnitOfWork unitOfWork)
    {
        _quizRepository = quizRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RequestResponse<Guid>> Handle(CreateQuizCommand request,CancellationToken cancellationToken)
    {
        var dto = request.Request;
        var quiz = new Quiz
        {
            Id = Guid.NewGuid(),
            DiplomaId = request.DiplomaId,
            Title = dto.Title.Trim(),
            Instructions = dto.Instructions?.Trim(),
            StartDate = QuizSettingsValidatorExtensions.NormalizeToUtc(dto.StartDate),
            EndDate = QuizSettingsValidatorExtensions.NormalizeToUtc(dto.EndDate),
            DurationMinutes = dto.DurationMinutes,
            PassScore = dto.PassScore == default ? QuizSettingsValidatorExtensions.DefaultPassScore : dto.PassScore,
            MaxAttempts = dto.MaxAttempts,
            Status = QuizStatus.Draft,
            PublishedAt = null
        };

        _quizRepository.Add(quiz);
        int result = await _unitOfWork.SaveChangesAsync(cancellationToken); 

        return RequestResponse<Guid>.OK(quiz.Id);
    }
}
