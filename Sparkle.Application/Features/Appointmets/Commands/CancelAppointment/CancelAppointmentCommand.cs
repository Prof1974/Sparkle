using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.Appointmets.Commands.CancelAppointment
{
    public class CancelAppointmentCommand : IRequest
    {
        public required Guid Id { get; set; }
    }

}
