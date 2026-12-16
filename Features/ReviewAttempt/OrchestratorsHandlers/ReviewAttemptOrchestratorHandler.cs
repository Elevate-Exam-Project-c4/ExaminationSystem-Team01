using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Enums;
using exam_system.Features.AnswerQuestion.Errors;
using exam_system.Features.AttemptAnswers.GetAllAtemptAnswers.Queries;
using exam_system.Features.AttemptQuestion.GetAllAttemptQuestions.Queries;
using exam_system.Features.GetCurrentUser.Queries;
using exam_system.Features.QuizAttempts.GetQuizAttemptById.Queries;
using exam_system.Features.ReviewAttempt.DTOs;
using exam_system.Features.ReviewAttempt.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.ReviewAttempt.Handlers
{
    public class ReviewAttemptOrchestratorHandler : IRequestHandler<ReviewAttemptOrchestrator, RequestResponse<AttemptReviewDto>>
    {
        private readonly IMediator _mediator;
        public ReviewAttemptOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<RequestResponse<AttemptReviewDto>> Handle(ReviewAttemptOrchestrator request , CancellationToken cancellationToken)
        {
            /*
             get all Attempt questions
             get all attempt answers
             loop on attempt answers and where => attempt questions contains attempt answer && selected choice is not Guid.empty => these are the answerd questions
             unanswerd are the difference between total and answerd 
             */

            // 1. Validate request IDs
            if (request.attemptId == Guid.Empty)
                return RequestResponse<AttemptReviewDto>.Fail(AnswerQuestionErrors.InvalidAttemptId);
            // get current user Id
            var userId = await _mediator.Send(new GetCurrentUserQuery(), cancellationToken);
            if (!userId.Success)
                return RequestResponse<AttemptReviewDto>.Fail(userId.Errors.ToArray());

            // 2. Get attempt by AttemptId and authenticated StudentId
            var attempt = await _mediator.Send(new GetQuizAttemptByIdQuery(request.attemptId), cancellationToken);
            if (!attempt.Success)
                return RequestResponse<AttemptReviewDto>.Fail(attempt.Errors.ToArray());

            // 3. Validate attempt ownership
            if (attempt.Data.StudentId.ToString() != userId.Data)
                return RequestResponse<AttemptReviewDto>.Fail(AnswerQuestionErrors.AttemptNotOwned);

            // 3.1 Validate attempt status
            if (attempt.Data.Status != AttemptStatus.InProgress)
                return RequestResponse<AttemptReviewDto>.Fail(AnswerQuestionErrors.AttemptNotActive);

            // 3.2 Validate attempt deadline
            var now = DateTime.UtcNow;

            if (attempt.Data.Deadline <= now)
            {
                return RequestResponse<AttemptReviewDto>.Fail(AnswerQuestionErrors.DeadlineExpired);
            }

            var allAttemptquestions = await _mediator.Send(new GetAllAttemptQuestionsQuery(request.attemptId) , cancellationToken);
            if(!allAttemptquestions.Success)
                return RequestResponse<AttemptReviewDto>.Fail(allAttemptquestions.Errors.ToArray());
            var allAttemptquestionIDs = allAttemptquestions.Data
                .Select((aq , index) => (aq.QuestionId , index))
                .ToDictionary(x => x.QuestionId, x => x.index);

            var allAttemptanswers = await _mediator.Send(new GetAllAtemptAnswersQuery(request.attemptId), cancellationToken);
            if (!allAttemptanswers.Success)
                return RequestResponse<AttemptReviewDto>.Fail(allAttemptanswers.Errors.ToArray());
            var allAttemptanswerIDs = allAttemptanswers.Data
                .Select(aq => aq.QuestionId);

            var finalQuestionReview = new List<AttemptQuestionReviewDto>();
            foreach (var questionId in allAttemptquestionIDs.Keys)
            {
                finalQuestionReview.Add(new AttemptQuestionReviewDto()
                {
                    QuestionId = questionId,
                    QuestionNumber = allAttemptquestionIDs[questionId] + 1,
                    IsAnswered = allAttemptanswerIDs.Contains(questionId) ? QuestionAnswerStatus.Answerd : QuestionAnswerStatus.UnAnswerd
                });   
            }
            var answersQuestions = allAttemptanswerIDs.Count();
            var AttemptReviewDTO = new AttemptReviewDto()
            {
                TotalQuestions = allAttemptquestionIDs.Count,
                AnsweredCount = answersQuestions,
                UnansweredCount = allAttemptquestionIDs.Count - answersQuestions,
                Questions = finalQuestionReview
            };
            return RequestResponse<AttemptReviewDto>.OK(AttemptReviewDTO);
        }
    }
}
