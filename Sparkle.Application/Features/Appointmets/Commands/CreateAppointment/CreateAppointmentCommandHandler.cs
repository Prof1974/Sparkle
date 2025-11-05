using Sparkle.Application.Contracts.Persistence;
using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Exceptions;
using Sparkle.Application.Notifications;
using Sparkle.Application.Utilities.Mediator;
using Sparkle.Domain.Entities;
using Sparkle.Domain.ValueObjects;

namespace Sparkle.Application.Features.Appointmets.Commands.CreateAppointment
{
    public class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand, Guid>
    {
        private readonly IAppointmentRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotifications _notifications;

        public CreateAppointmentCommandHandler(IAppointmentRepository repository, IUnitOfWork unitOfWork, 
            INotifications notifications)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _notifications = notifications;
        }

        public async Task<Guid> Handle(CreateAppointmentCommand request)
        {
            if (await _repository.OverlapExists(request.DentistId, request.StartDate,
                request.EndDate))
                throw new CustomValidationException("The dentist have an appointment that overlaps");

            var timeInterval = TimeInterval.Create(request.StartDate, request.EndDate);
            var appointment = Appointment.Create(request.PatientId, request.DentistId, request.DentalOfficeId,
                timeInterval);

            Guid? id = null;

            try
            {
                var result = await _repository.Add(appointment);
                await _unitOfWork.Commit();
                id = result.Id;
            }
            catch (Exception)
            {
                await _unitOfWork.Rollback();
                throw;
            }

            var appointmentDB = await _repository.GetById(id.Value);
            var notificationDTO = appointmentDB!.ToDto();
            await _notifications.SendAppointmentConfirmation(notificationDTO);
            return id.Value;
        }
    }
}
