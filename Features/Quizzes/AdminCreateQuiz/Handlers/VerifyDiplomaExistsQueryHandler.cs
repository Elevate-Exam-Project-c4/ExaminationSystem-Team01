using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Quizzes.AdminCreateQuiz.Queries;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Quizzes.AdminCreateQuiz.Handlers;

public sealed class VerifyDiplomaExistsQueryHandler : IRequestHandler<VerifyDiplomaExistsQuery, RequestResponse>
{
    private readonly IGenericRepository<Diploma> _diplomaRepository;

    public VerifyDiplomaExistsQueryHandler(IGenericRepository<Diploma> diplomaRepository)
    {
        _diplomaRepository = diplomaRepository;
    }

    public async Task<RequestResponse> Handle(VerifyDiplomaExistsQuery request,CancellationToken cancellationToken)
    {
        var exists = await _diplomaRepository.GetAllAsNoTracking().AnyAsync(d => d.Id == request.DiplomaId, cancellationToken);

        return exists? RequestResponse.OK(): RequestResponse.Fail(Error.NotFound("Diploma.NotFound", $"Diploma with id '{request.DiplomaId}' was not found."));
    }
}

