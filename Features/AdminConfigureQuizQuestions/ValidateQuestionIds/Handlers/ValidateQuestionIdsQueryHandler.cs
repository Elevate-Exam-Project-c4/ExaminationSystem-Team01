using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.AdminConfigureQuizQuestions.ValidateQuestionIds.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.AdminConfigureQuizQuestions.ValidateQuestions.Handlers
{
    public class ValidateQuestionIdsQueryHandler : IRequestHandler<ValidateQuestionIdsQuery, RequestResponse<List<Guid>>>
    {
        private readonly IGenericRepository<Question> _questionRepository;
        public ValidateQuestionIdsQueryHandler(IGenericRepository<Question> questionRepository)
        {
            _questionRepository = questionRepository;
        }

        public async Task<RequestResponse<List<Guid>>> Handle(ValidateQuestionIdsQuery request,CancellationToken cancellationToken)
        {
            var existingQuestionIds = await _questionRepository.GetAll()
                .Where(q => request.QuestionIds.Contains(q.Id))
                .Select(q => q.Id)
                .ToListAsync(cancellationToken);

            return RequestResponse<List<Guid>>.OK(existingQuestionIds);
        }
    }
}