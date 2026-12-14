//using exam_system.Domain.Entities.Examination_Assessment;
//using exam_system.Domain.Enums;
//using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Commands;
//using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.DTOs;
//using exam_system.Features.Attempts.SubmitAttempt.Commands;
//using exam_system.Features.Shared.Results;
//using exam_system.Persistence.DataAccess;
//using Microsoft.EntityFrameworkCore;
//using MediatR;
//using Microsoft.Extensions.Options;

//namespace exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Handlers
//{     public  class FinalizeOverdueAttemptsCommandHandler : IRequestHandler<FinalizeOverdueAttemptsCommand, RequestResponse<FinalizeOverdueAttemptsResultDto>>
//    {
//        private readonly IGenericRepository<QuizAttempt> _attemptRepository;
//        private readonly IMediator _mediator;
//        private readonly AttemptFinalizerSettings _settings;

//        public FinalizeOverdueAttemptsCommandHandler( IGenericRepository<QuizAttempt> attemptRepository, IMediator mediator,IOptions<AttemptFinalizerSettings> settings)
//        {
//            _attemptRepository = attemptRepository;
//            _mediator = mediator;
//            _settings = settings.Value;
//        }

//        public async Task<RequestResponse<FinalizeOverdueAttemptsResultDto>> Handle( FinalizeOverdueAttemptsCommand request, CancellationToken cancellationToken)
//        {
//            var utcNow = DateTime.UtcNow;
//            var overdueAttemptIds = await _attemptRepository.GetAllAsNoTracking()
//                .Where(a => a.Status == AttemptStatus.InProgress && a.Deadline <= utcNow)
//                .OrderBy(a => a.Deadline)
//                .Select(a => a.Id)
//                .Take(_settings.BatchSize)
//                .ToListAsync(cancellationToken);

//            var finalized = 0;
//            var alreadyFinalized = 0;
//            var failed = 0;

//            foreach (var attemptId in overdueAttemptIds)
//            {
                
//                var result = await _mediator.Send(new SubmitAttemptCommand(attemptId, null), cancellationToken);

//                if (!result.Success)
//                {
//                    failed++;
//                    continue;
//                }

//                if (result.Data.Outcome == AttemptSubmissionOutcome.AlreadyFinalized)
//                    alreadyFinalized++;
//                else
//                    finalized++;
//            }

//            return RequestResponse<FinalizeOverdueAttemptsResultDto>.OK(new FinalizeOverdueAttemptsResultDto( ExaminedAttempts: overdueAttemptIds.Count,FinalizedAttempts: finalized, AlreadyFinalizedAttempts: alreadyFinalized, FailedAttempts: failed));
//        }
//    }
//}
