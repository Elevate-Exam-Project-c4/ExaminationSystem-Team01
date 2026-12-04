using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Commands;
using exam_system.Features.Quizzes.AdminUpdateQuiz.Orchestrators;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminUpdateQuiz.Handlers
{
    public class UpdateQuizOrchestratorCommandHandler: IRequestHandler<UpdateQuizOrchestratorCommand, RequestResponse<bool>>
    {
        private readonly IMediator _mediator;
        private readonly IValidator<UpdateQuizOrchestratorCommand> _validator;
        private readonly IGenericRepository<QuizAttempt> _attemptRepository;

        public UpdateQuizOrchestratorCommandHandler(IMediator mediator, IValidator<UpdateQuizOrchestratorCommand> validator, IGenericRepository<QuizAttempt> attemptRepository)
        {
            _mediator = mediator;
            _validator = validator;
            _attemptRepository = attemptRepository;
        }

        public async Task<RequestResponse<bool>> Handle(UpdateQuizOrchestratorCommand request, CancellationToken cancellationToken)
        {
            ValidationResult validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
                return RequestResponse<bool>.Fail(validationResult.ToValidationErrors());

            bool hasAttemptsStarted = await _attemptRepository.GetAllAsNoTracking().AnyAsync(x => x.QuizId == request.QuizId, cancellationToken);

            return await _mediator.Send(new UpdateQuizCommand(request.QuizId, request.Request, hasAttemptsStarted), cancellationToken);
        }
    }


}