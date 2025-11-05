using Sparkle.Domain.Entities;

namespace Sparkle.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail
{
    internal static class MapperExtensions
    {
        public static DentalOfficeDetailDTO ToDTO(this DentalOffice dentalOffice)
        {
            var dto = new DentalOfficeDetailDTO
            {
                Id = dentalOffice.Id,
                Name = dentalOffice.Name
            };

            return dto;
        }
    }
}
