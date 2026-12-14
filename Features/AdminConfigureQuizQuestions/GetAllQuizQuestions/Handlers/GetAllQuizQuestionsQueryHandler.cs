using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.DTOs;
using exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.Handlers
{
    public class GetAllQuizQuestionsQueryHandler : IRequestHandler<GetAllQuizQuestionsQuery, RequestResponse<PaginatedResult<GetAllQuizQuestionsDTO>>>
    {
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
        public GetAllQuizQuestionsQueryHandler(IGenericRepository<QuizQuestion> quizQuestionRepository)
        {
            _quizQuestionRepository = quizQuestionRepository;
        }
        public async Task<RequestResponse<PaginatedResult<GetAllQuizQuestionsDTO>>> Handle(GetAllQuizQuestionsQuery request, CancellationToken cancellationToken)
        {
            if(request.quizId == Guid.Empty)
            {
                return RequestResponse<PaginatedResult<GetAllQuizQuestionsDTO>>.Fail(QuizQuestionErrors.InvalidQuizId);
            }
            var quizQuestions = await _quizQuestionRepository.GetAll()
                .Where(qq => qq.QuizId == request.quizId)
                .OrderBy(qq => qq.OrderIndex)
                .Select(qq => new GetAllQuizQuestionsDTO
                {
                    QuestionId = qq.QuestionId,
                    QuizId = qq.QuizId,
                    OrderIndex = qq.OrderIndex
                })
                .ToPagedResultAsync(request.Pagination);

            //if(quizQuestions.Items.Count == 0)
            //{
            //    return RequestResponse<PaginatedResult<GetAllQuizQuestionsDTO>>.Fail(QuizQuestionErrors.QuizOrQuestionNotFound);
            //}
            return RequestResponse<PaginatedResult<GetAllQuizQuestionsDTO>>.OK(quizQuestions);
        }
    }
}
