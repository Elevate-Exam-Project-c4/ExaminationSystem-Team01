using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Features.AnswerQuestion.Errors;
using exam_system.Features.QuizAttempts.GetQuizAttemptById.DTOs;
using exam_system.Features.QuizAttempts.GetQuizAttemptById.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.QuizAttempts.GetQuizAttemptById.Handlers
{
    public class GetQuizAttemptByIdQueryHandler : IRequestHandler<GetQuizAttemptByIdQuery , RequestResponse<GetQuizAttemptByIdDTO>>
    {
        private readonly IGenericRepository<QuizAttempt> _repository;
        public GetQuizAttemptByIdQueryHandler(IGenericRepository<QuizAttempt> repository)
        {
            _repository = repository;
        }
        public async Task<RequestResponse<GetQuizAttemptByIdDTO>> Handle(GetQuizAttemptByIdQuery request , CancellationToken cancellationToken)
        {
            if (request.attemptId == Guid.Empty)
                return RequestResponse<GetQuizAttemptByIdDTO>.Fail(AnswerQuestionErrors.InvalidAttemptId);
            var attempt = await _repository.GetAll()
                .Where(a => a.Id == request.attemptId)
                .FirstOrDefaultAsync(cancellationToken);
            if(attempt is null)
                return RequestResponse<GetQuizAttemptByIdDTO>.Fail(AnswerQuestionErrors.AttemptNotFound);
            var DTO = new GetQuizAttemptByIdDTO
            {
                AttemptId = attempt.Id,
                StudentId = attempt.StudentId,
                Status = attempt.Status,
                Deadline = attempt.Deadline
            };
            return RequestResponse<GetQuizAttemptByIdDTO>.OK(DTO);
        }
    }
}
