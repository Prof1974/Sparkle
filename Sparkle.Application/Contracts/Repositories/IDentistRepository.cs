using Sparkle.Application.Features.Dentists.Queries.GetDentistsList;
using Sparkle.Domain.Entities;

namespace Sparkle.Application.Contracts.Repositories
{
    public interface IDentistRepository : IRepository<Dentist>
    {
        Task<IEnumerable<Dentist>> GetFiltered(DentistsFilterDTO filter);
    }


}
