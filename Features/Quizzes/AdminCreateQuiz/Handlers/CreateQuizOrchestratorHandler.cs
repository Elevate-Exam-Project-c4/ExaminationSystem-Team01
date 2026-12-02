using Azure.Core;
using exam_system.Features.Quizzes.AdminCreateQuiz.Commands;
using exam_system.Features.Quizzes.AdminCreateQuiz.DTOs;
using exam_system.Features.Quizzes.AdminCreateQuiz.Orchestrators;
using exam_system.Features.Quizzes.AdminCreateQuiz.Queries;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using FluentValidation;
using MediatR;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Handlers
{
    public class CreateQuizOrchestratorHandler: IRequestHandler<CreateQuizOrchestratorCommand, RequestResponse<Guid>>
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateQuizOrchestratorCommand> _validator;

        public CreateQuizOrchestratorHandler(IMediator mediator,IUnitOfWork unitOfWork,IValidator<CreateQuizOrchestratorCommand> validator)
        {
            _mediator = mediator;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task<RequestResponse<Guid>> Handle(CreateQuizOrchestratorCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
                return RequestResponse<Guid>.Fail(validationResult.ToValidationErrors());

            var diplomaCheck = await _mediator.Send(new VerifyDiplomaExistsQuery(request.DiplomaId), cancellationToken);

            if (!diplomaCheck.Success)
                return RequestResponse<Guid>.Fail([.. diplomaCheck.Errors]);

            return await _mediator.Send(new CreateQuizCommand(request.DiplomaId, request.Request), cancellationToken);
        }
    }
}