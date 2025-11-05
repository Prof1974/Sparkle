using Sparkle.Application.Utilities.Common;
using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.Patients.Queries.GetPatientList
{
    public class GetPatientsListQuery : PatientsFilterDTO, IRequest<PaginatedDTO<PatientListDTO>>
    {
    }
}
