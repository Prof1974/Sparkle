using Microsoft.EntityFrameworkCore;
using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Features.Dentists.Queries.GetDentistsList;
using Sparkle.Domain.Entities;
using Sparkle.Persistence.Utilities;

namespace Sparkle.Persistence.Repositories
{
    public class DentistRepository : Repository<Dentist>, IDentistRepository
    {
        private readonly SparkleDbContext context;

        public DentistRepository(SparkleDbContext context)
            : base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Dentist>> GetFiltered(DentistsFilterDTO filter)
        {
            var queryable = context.Dentists.AsQueryable();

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
