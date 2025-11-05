using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail
{
    public class GetDentalOfficeDetailQuery : IRequest<DentalOfficeDetailDTO>
    {
        public required Guid Id { get; set; }
    }
}
