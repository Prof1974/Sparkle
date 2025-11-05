using Sparkle.Application.Notifications;
using Sparkle.Domain.Entities;

namespace Sparkle.Application.Features.Appointmets.Commands.SendAppointmentReminder
{
    internal static class MapperExtensions
    {
        internal static AppointmentReminderDTO ToDto(this Appointment appointment)
        {
            return new AppointmentReminderDTO
            {
                Id = appointment.Id,
                Date = appointment.TimeInterval.Start,
                Patient = appointment.Patient!.Name,
                Patient_Email = appointment.Patient!.Email.Value,
                Dentist = appointment.Dentist!.Name,
                DentalOffice = appointment.DentalOffice!.Name
            };
        }
    }

}
