using Sparkle.Domain.Entities;

namespace Sparkle.Application.Features.Patients.Queries.GetPatientDetail
{
    internal static class MapperExtensions
    {
        internal static PatientDetailDTO ToDto(this Patient patient)
        {
            return new PatientDetailDTO
            {
                Id = patient.Id,
                Name = patient.Name,
                Email = patient.Email.Value
            };
        }
    }

}
