using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Features.Appointmets.Queries.GetAppointmentsList;
using Sparkle.Application.Notifications;
using Sparkle.Application.Utilities.Mediator;
using Sparkle.Domain.Enum;

namespace Sparkle.Application.Features.Appointmets.Commands.SendAppointmentReminder
{
    public class SendAppointmentReminderCommandHandler : IRequestHandler<SendAppointmentReminderCommand>
    {
        private readonly IAppointmentRepository repository;
        private readonly INotifications notifications;

        public SendAppointmentReminderCommandHandler(IAppointmentRepository repository,
            INotifications notifications)
        {
            this.repository = repository;
            this.notifications = notifications;
        }

        public async Task Handle(SendAppointmentReminderCommand request)
        {
            var startDate = DateTime.UtcNow.Date.AddDays(1);
            var endDate = startDate.AddDays(1);
            var filter = new AppointmentsFilterDTO
            {
                StartDate = startDate,
                EndDate = endDate,
                AppointmentStatus = AppointmentStatus.Scheduled
            };

            var appointments = await repository.GetFiltered(filter);

            foreach (var appointment in appointments)
            {
                var dto = appointment.ToDto();
                await notifications.SendAppointmentReminder(dto);
            }

        }
    }

}
