using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.AdminConfigureQuizQuestions.Errors;
using exam_system.Features.AdminConfigureQuizQuestions.GetAllQuizQuestions.DTOs;
using exam_system.Features.AdminConfigureQuizQuestions.GetQuizQuestionById.DTOs;
using exam_system.Features.AdminConfigureQuizQuestions.GetQuizQuestionById.Queries;
using exam_system.Features.Shared;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Net.Quic;
namespace exam_system.Features.AdminConfigureQuizQuestions.GetQuizQuestionById.Handlers
{
    public class GetQuizQuestionByIdQueryHandler : IRequestHandler<GetQuizQuestionByIdQuery, RequestResponse<GetQuizQuestionsByIdDTO>>
    {
        private readonly IGenericRepository<QuizQuestion> _quizQuestionRepository;
        public GetQuizQuestionByIdQueryHandler(IGenericRepository<QuizQuestion> quizQuestionRepository)
        {
            _quizQuestionRepository = quizQuestionRepository;
        }

        public async Task<RequestResponse<GetQuizQuestionsByIdDTO>> Handle(GetQuizQuestionByIdQuery request, CancellationToken cancellationToken)
        {
            if (request.quizId == Guid.Empty)
            {
                return RequestResponse<GetQuizQuestionsByIdDTO>.Fail(
                    QuizQuestionErrors.InvalidQuizId);
            }

            if (request.questionId == Guid.Empty)
            {
                return RequestResponse<GetQuizQuestionsByIdDTO>.Fail(
                    QuizQuestionErrors.InvalidQuestionId);
            }
            var quizQuestion = await _quizQuestionRepository.GetAll()
                .Where(qq => qq.QuizId == request.quizId && qq.QuestionId == request.questionId)
                .Select(qq => new GetQuizQuestionsByIdDTO
                {
                    QuizId = qq.QuizId,
                    QuestionId = qq.QuestionId,
                    OrderIndex = qq.OrderIndex
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (quizQuestion == null)
            {
                return RequestResponse<GetQuizQuestionsByIdDTO>.Fail(QuizQuestionErrors.QuizOrQuestionNotFound);
            }
            return RequestResponse<GetQuizQuestionsByIdDTO>.OK(quizQuestion);
        }
    }
}
