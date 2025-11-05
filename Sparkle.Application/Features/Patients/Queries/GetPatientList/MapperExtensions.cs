using Sparkle.Domain.Entities;

namespace Sparkle.Application.Features.Patients.Queries.GetPatientList
{
    internal static class MapperExtensions
    {
        internal static PatientListDTO ToDto(this Patient patient)
        {
            return new PatientListDTO
            {
                Id = patient.Id,
                Name = patient.Name,
                Email = patient.Email.Value
            };
        }
    }
}
