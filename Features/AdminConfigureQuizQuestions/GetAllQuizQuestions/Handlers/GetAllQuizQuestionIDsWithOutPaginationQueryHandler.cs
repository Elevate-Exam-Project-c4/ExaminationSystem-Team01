using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.DTOs;
using exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.Handlers
{
    public class GetAllQuizQuestionIDsWithOutPaginationQueryHandler : IRequestHandler<GetAllQuizQuestionIDsWithOutPaginationQuery, RequestResponse<IEnumerable<GetAllQuizQuestionsWithOutPaginationDTO>>>
    {
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
        public GetAllQuizQuestionIDsWithOutPaginationQueryHandler(IGenericRepository<QuizQuestion> quizQuestionRepository)
        {
            _quizQuestionRepository = quizQuestionRepository;
        }
        public async Task<RequestResponse<IEnumerable<GetAllQuizQuestionsWithOutPaginationDTO>>> Handle(GetAllQuizQuestionIDsWithOutPaginationQuery request, CancellationToken cancellationToken)
        {
            if (request.quizId == Guid.Empty)
            {
                return RequestResponse<IEnumerable<GetAllQuizQuestionsWithOutPaginationDTO>>.Fail(QuizQuestionErrors.InvalidQuizId);
            }
            var existingQuestionIds = await _quizQuestionRepository.GetAll()
                .Where(x => x.QuizId == request.quizId)
                .OrderBy(x => x.OrderIndex)
                .Select(x => new GetAllQuizQuestionsWithOutPaginationDTO
                {
                    QuestionId = x.QuestionId
                })
                .ToListAsync(cancellationToken);
            //if (quizQuestions.Count == 0)
            //{
            //    return RequestResponse<IEnumerable<GetAllQuizQuestionsDTO>>.Fail(QuizQuestionErrors.QuizOrQuestionNotFound);
            //}

            return RequestResponse<IEnumerable<GetAllQuizQuestionsWithOutPaginationDTO>>.OK(existingQuestionIds);
            
        }
    }
}

