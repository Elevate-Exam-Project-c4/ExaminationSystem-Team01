using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Diplomas.AdminUpdateDiploma.Commands;
using exam_system.Features.Diplomas.Common;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Diplomas.AdminUpdateDiploma.Handlers
{
    public class UpdateDiplomaCommandHandler : IRequestHandler<UpdateDiplomaCommand, RequestResponse>
    {
        private readonly IGenericRepository<Diploma> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateDiplomaCommandHandler(IGenericRepository<Diploma> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse> Handle(UpdateDiplomaCommand request, CancellationToken cancellationToken)
        {
            var diploma = await _repository.GetByIdAsync(request.DiplomaId, cancellationToken);
            if (diploma == null)
            {
                return RequestResponse.Fail(
                    Error.NotFound("Diploma.NotFound", "No Diploma with this id exists")
                    );
            }

            diploma.Title = request.Title.Trim();
            diploma.Description = DiplomaRules.NormalizeDescription(request.Description);

            _repository.Update(diploma);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return RequestResponse.OK();
        }
    }
}
