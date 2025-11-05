using Sparkle.Application.Features.Patients.Queries.GetPatientList;
using Sparkle.Domain.Entities;

namespace Sparkle.Application.Contracts.Repositories
{
    public interface IPatientRepository : IRepository<Patient>
    {
        Task<IEnumerable<Patient>> GetFiltered(PatientsFilterDTO filter);
    }
}
