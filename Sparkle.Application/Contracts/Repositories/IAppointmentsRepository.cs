using Sparkle.Application.Features.Appointmets.Queries.GetAppointmentsList;
using Sparkle.Domain.Entities;

namespace Sparkle.Application.Contracts.Repositories
{
    public interface IAppointmentRepository : IRepository<Appointment>
    {
        Task<bool> OverlapExists(Guid dentistId, DateTime start, DateTime end);
        new Task<Appointment?> GetById(Guid id);

        Task<IEnumerable<Appointment>> GetFiltered(AppointmentsFilterDTO appointmentsFilterDTO);

    }

}
