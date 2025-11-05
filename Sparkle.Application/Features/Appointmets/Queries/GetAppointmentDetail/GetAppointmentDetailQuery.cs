using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.Appointmets.Queries.GetAppointmentDetail
{
    public class GetAppointmentDetailQuery : IRequest<AppointmentDetailDTO>
    {
        public required Guid Id { get; set; }
    }

}
