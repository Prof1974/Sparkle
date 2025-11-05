using Sparkle.Application.Utilities.Common;
using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.Dentists.Queries.GetDentistsList
{
    public class GetDentistsListQuery : DentistsFilterDTO, IRequest<PaginatedDTO<DentistListDTO>>
    {
    }

}
