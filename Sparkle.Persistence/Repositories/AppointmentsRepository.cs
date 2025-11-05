using Microsoft.EntityFrameworkCore;
using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Features.Appointmets.Queries.GetAppointmentsList;
using Sparkle.Domain.Entities;
using Sparkle.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Persistence.Repositories
{
    public class AppointmentsRepository : Repository<Appointment>, IAppointmentRepository
    {
        private readonly SparkleDbContext _context;

        public AppointmentsRepository(SparkleDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> OverlapExists(Guid dentistId, DateTime start, DateTime end)
        {
            return await _context.Appointments
                .Where(x => x.DentistId == dentistId && x.Status == AppointmentStatus.Scheduled
                && start < x.TimeInterval.End && end > x.TimeInterval.Start
                ).AnyAsync();
        }

        new public async Task<Appointment?> GetById(Guid id)
        {
            return await _context.Appointments
                .Include(x => x.Patient)
                .Include(x => x.Dentist)
                .Include(x => x.DentalOffice)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Appointment>> GetFiltered(AppointmentsFilterDTO appointmentsFilterDTO)
        {
            var queryable = _context.Appointments
                            .Include(x => x.DentalOffice)
                            .Include(x => x.Dentist)
                            .Include(x => x.Patient)
                            .AsQueryable();

            if (appointmentsFilterDTO.DentalOfficeId is not null)
            {
                queryable = queryable.Where(x => x.DentalOfficeId == appointmentsFilterDTO.DentalOfficeId);
            }

            if (appointmentsFilterDTO.PatientId is not null)
            {
                queryable = queryable.Where(x => x.PatientId == appointmentsFilterDTO.PatientId);
            }

            if (appointmentsFilterDTO.DentistId is not null)
            {
                queryable = queryable.Where(x => x.DentistId == appointmentsFilterDTO.DentistId);
            }

            if (appointmentsFilterDTO.AppointmentStatus is not null)
            {
                queryable = queryable.Where(x => x.Status == appointmentsFilterDTO.AppointmentStatus);
            }

            return await queryable.Where(x => x.TimeInterval.Start >= appointmentsFilterDTO.StartDate
            && x.TimeInterval.End <= appointmentsFilterDTO.EndDate)
                .OrderBy(x => x.TimeInterval.Start)
                .ToListAsync();
        }


    }
}
