using Sparkle.Domain.Entities;

namespace Sparkle.Application.Features.Appointmets.Queries.GetAppointmentsList
{
    internal static class MapperExtensions
    {
        internal static AppointmentsListDTO ToDto(this Appointment appointment)
        {
            return new AppointmentsListDTO
            {
                Id = appointment.Id,
                StartDate = appointment.TimeInterval.Start,
                EndDate = appointment.TimeInterval.End,
                DentalOffice = appointment.DentalOffice!.Name,
                Dentist = appointment.Dentist!.Name,
                Patient = appointment.Patient!.Name,
                Status = appointment.Status.ToString()
            };
        }
    }

}
