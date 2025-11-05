using Sparkle.Application.Contracts.Repositories;
using Sparkle.Domain.Entities;

namespace Sparkle.Persistence.Repositories
{
    public class DentalOfficeRepository : Repository<DentalOffice>, IDentalOfficeRepository
    {
        public DentalOfficeRepository(SparkleDbContext context) : base(context)
        {
        }
    }
}
