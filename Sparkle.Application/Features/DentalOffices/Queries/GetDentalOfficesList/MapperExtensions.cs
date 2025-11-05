using Sparkle.Domain.Entities;

namespace Sparkle.Application.Features.DentalOffices.Queries.GetDentalOfficesList
{
    public static class MapperExtensions
    {
        public static DentalOfficesListDTO ToDTO(this DentalOffice dentalOffice)
        {
            var dto = new DentalOfficesListDTO
            {
                Id = dentalOffice.Id,
                Name = dentalOffice.Name
            };

            return dto;
        }
    }
}
