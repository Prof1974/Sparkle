using Sparkle.Domain.Enum;
using Sparkle.Domain.Exceptions;
using Sparkle.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Domain.Entities
{
    public class Appointment
    {
        public Guid Id { get; private set; }
        public Guid PatientId { get; private set; }
        public Guid DentistId { get; private set; }
        public Guid DentalOfficeId { get; private set; }
        public AppointmentStatus Status { get; private set; }
        public TimeInterval TimeInterval { get; private set; } = null!;
        public Patient? Patient { get; private set; }
        public Dentist? Dentist { get; private set; }
        public DentalOffice? DentalOffice { get; private set; }

        private Appointment() { } // Required by Entity Framework Core

        private Appointment(Guid patientId, Guid dentistId, Guid dentalOfficeId, TimeInterval timeInterval)
        {
            PatientId = patientId;
            DentistId = dentistId;
            DentalOfficeId = dentalOfficeId;
            TimeInterval = timeInterval;
            Status = AppointmentStatus.Scheduled;
            Id = Guid.CreateVersion7();            
        }

        public static Appointment Create(Guid patientId, Guid dentistId, Guid dentalOfficeId, TimeInterval timeInterval)
        {
            if (timeInterval.Start < DateTime.UtcNow)
            {
                throw BusinessRuleExceptions.Create("The start time cannot be in the past.");
            }

            return new Appointment(patientId, dentistId, dentalOfficeId, timeInterval);
        }

        public void Cancel()
        {
            if (Status != AppointmentStatus.Scheduled)
            {
                throw BusinessRuleExceptions.Create("Only scheduled appointments can be scheduled.");
            }

            Status = AppointmentStatus.Cancelled;
        }

        public void Complete()
        {
            if (Status != AppointmentStatus.Scheduled)
            {
                throw BusinessRuleExceptions.Create("Only scheduled appointments can be completed.");
            }

            Status = AppointmentStatus.Completed;
        }
    }
}
