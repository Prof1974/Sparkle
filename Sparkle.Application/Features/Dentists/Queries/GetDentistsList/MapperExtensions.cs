using Sparkle.Domain.Entities;

namespace Sparkle.Application.Features.Dentists.Queries.GetDentistsList
{
    internal static class MapperExtensions
    {
        internal static DentistListDTO ToDto(this Dentist Dentist)
        {
            return new DentistListDTO
            {
                Id = Dentist.Id,
                Name = Dentist.Name,
                Email = Dentist.Email.Value
            };
        }
    }

}
