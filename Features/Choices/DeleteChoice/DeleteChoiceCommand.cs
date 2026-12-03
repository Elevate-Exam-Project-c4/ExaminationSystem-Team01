using exam_system.Features.Shared.Results;
using MediatR;

namespace exam_system.Features.Choices.DeleteChoice
{
    public record DeleteChoiceCommand(Guid id) : IRequest<RequestResponse>; 
    
}
