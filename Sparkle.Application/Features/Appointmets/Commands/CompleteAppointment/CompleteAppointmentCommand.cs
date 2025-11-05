using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.Appointmets.Commands.CompleteAppointment
{
    public class CompleteAppointmentCommand : IRequest
    {
        public required Guid Id { get; set; }
    }

}
