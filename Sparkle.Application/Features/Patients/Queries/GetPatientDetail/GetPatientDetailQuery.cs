using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.Patients.Queries.GetPatientDetail
{
    public class GetPatientDetailQuery : IRequest<PatientDetailDTO>
    {
        public required Guid Id { get; set; }
    }

}
