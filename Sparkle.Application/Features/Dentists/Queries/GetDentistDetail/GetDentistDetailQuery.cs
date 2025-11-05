using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.Dentists.Queries.GetDentistDetail
{
    public class GetDentistDetailQuery : IRequest<DentistDetailDTO>
    {
        public required Guid Id { get; set; }
    }

}
