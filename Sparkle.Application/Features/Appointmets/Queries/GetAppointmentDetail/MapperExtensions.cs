using Sparkle.Domain.Entities;

namespace Sparkle.Application.Features.Appointmets.Queries.GetAppointmentDetail
{
    internal static class MapperExtensions
    {
        internal static AppointmentDetailDTO ToDto(this Appointment appointment)
        {
            return new AppointmentDetailDTO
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
