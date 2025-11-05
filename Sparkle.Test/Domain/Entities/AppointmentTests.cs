using Sparkle.Domain.Entities;
using Sparkle.Domain.Enum;
using Sparkle.Domain.Exceptions;
using Sparkle.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Test.Domain.Entities
{
    [TestClass]
    public class AppointmentTests
    {
        /* Prepare required variables */
        private Guid _patientId = Guid.NewGuid();
        private Guid _dentistId = Guid.NewGuid();
        private Guid _dentalOfficeId = Guid.NewGuid();
        private TimeInterval _interval = TimeInterval.Create(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(2));

        [TestMethod]
        public void Constructor_ValidAppointment_StatusIsScheduled()
        {
            var appointment = Appointment.Create(_patientId, _dentistId, _dentalOfficeId, _interval);

            Assert.AreEqual(_patientId, appointment.PatientId);
            Assert.AreEqual(_dentistId, appointment.DentistId);
            Assert.AreEqual(_dentalOfficeId , appointment.DentalOfficeId);
            Assert.AreEqual(_interval, appointment.TimeInterval);
            Assert.AreEqual(AppointmentStatus.Scheduled, appointment.Status);
            Assert.AreNotEqual(Guid.Empty, appointment.Id);
        }

        [TestMethod]
        [ExpectedException(typeof(BusinessRuleExceptions))]
        public void Constructor_StartTimeInThePast_Throws()
        {
            var interval = TimeInterval.Create(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow);
            Appointment.Create(_patientId, _dentistId, _dentalOfficeId, interval);
        }

        [TestMethod]
        public void Cancel_CancellingAppointment_ChangeStatusToCancel()
        {
            var appointment = Appointment.Create(_patientId, _dentistId, _dentalOfficeId, _interval);
            appointment.Cancel();
            Assert.AreEqual(AppointmentStatus.Cancelled, appointment.Status);
        }

        [TestMethod]
        [ExpectedException(typeof(BusinessRuleExceptions))]
        public void Cancel_CancellingAppointment_ThrowIfStatusIsNotScheduled()
        {
            var appointment = Appointment.Create(_patientId, _dentistId, _dentalOfficeId, _interval);
            appointment.Cancel();
            appointment.Cancel();
        }

        [TestMethod]
        public void Complete_CompletingAppointment_ChangeStatusToComplete()
        {
            var appointment = Appointment.Create(_patientId, _dentistId, _dentalOfficeId, _interval);
            appointment.Complete();
            Assert.AreEqual(AppointmentStatus.Completed, appointment.Status);
        }

        [TestMethod]
        [ExpectedException(typeof(BusinessRuleExceptions))]
        public void Complete_CompletingAppointment_ThrowIfStatusIsNotScheduled()
        {
            var appointment = Appointment.Create(_patientId, _dentistId, _dentalOfficeId, _interval);
            appointment.Cancel();
            appointment.Complete();
        }

    }
}
