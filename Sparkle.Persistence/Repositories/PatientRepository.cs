using Microsoft.EntityFrameworkCore;
using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Features.Patients.Queries.GetPatientList;
using Sparkle.Domain.Entities;
using Sparkle.Persistence.Utilities;

namespace Sparkle.Persistence.Repositories
{
    public class PatientRepository : Repository<Patient>, IPatientRepository
    {
        private readonly SparkleDbContext _context;

        public PatientRepository(SparkleDbContext context)
            : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Patient>> GetFiltered(PatientsFilterDTO filter)
        {
            var queryable = _context.Patients.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                queryable = queryable.Where(x => x.Name.Contains(filter.Name));
            }

            if (!string.IsNullOrWhiteSpace(filter.Email))
            {
                queryable = queryable.Where(x => x.Email.Value.Contains(filter.Email));
            }


            return await queryable.OrderBy(x => x.Name).Paginate(filter.Page, filter.RecordsPerPage)
                .ToListAsync();

        }
    }
}
