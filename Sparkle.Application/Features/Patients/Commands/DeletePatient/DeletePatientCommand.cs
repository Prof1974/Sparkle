using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.Patients.Commands.DeletePatient
{
    public class DeletePatientCommand : IRequest
    {
        public required Guid Id { get; set; }
    }
}
