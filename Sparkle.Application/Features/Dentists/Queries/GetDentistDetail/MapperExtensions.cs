using Sparkle.Domain.Entities;

namespace Sparkle.Application.Features.Dentists.Queries.GetDentistDetail
{
    internal static class MapperExtensions
    {
        internal static DentistDetailDTO ToDto(this Dentist Dentist)
        {
            return new DentistDetailDTO
            {
                Id = Dentist.Id,
                Name = Dentist.Name,
                Email = Dentist.Email.Value
            };
        }
    }

}
