using exam_system.Domain.Entities.ContentManagement;
using exam_system.Features.Diplomas.AdminCreateDiploma.Commands;
using exam_system.Features.Diplomas.Common;
using exam_system.Features.Shared.Results;
using exam_system.Persistence.DataAccess;
using MediatR;

namespace exam_system.Features.Diplomas.AdminCreateDiploma.Handlers
{
    public class CreateDiplomaCommandHandler : IRequestHandler<CreateDiplomaCommand, RequestResponse<Guid>>
    {
        private readonly IGenericRepository<Diploma> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateDiplomaCommandHandler(IGenericRepository<Diploma> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<RequestResponse<Guid>> Handle(CreateDiplomaCommand request, CancellationToken cancellationToken)
        {
            var diploma = new Diploma
            {
                Title = request.Title.Trim(),
                Description = DiplomaRules.NormalizeDescription(request.Description)
            };
            
            _repository.Add(diploma);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RequestResponse<Guid>.OK(diploma.Id);
        }
    }
}
