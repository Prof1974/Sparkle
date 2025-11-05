using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.Appointmets.Queries.GetAppointmentsList
{
    public class GetAppointmentsListQueryHandler : IRequestHandler<GetAppointmentsListQuery, List<AppointmentsListDTO>>
    {
        private readonly IAppointmentRepository repository;

        public GetAppointmentsListQueryHandler(IAppointmentRepository repository)
        {
            this.repository = repository;
        }

        public async Task<List<AppointmentsListDTO>> Handle(GetAppointmentsListQuery request)
        {
            var appointments = await repository.GetFiltered(request);
            var appointmentsDTO = appointments.Select(appointment => appointment.ToDto()).ToList();
            return appointmentsDTO;
        }
    }

}
