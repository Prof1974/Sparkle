using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Utilities.Common;
using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.Dentists.Queries.GetDentistsList
{
    public class GetDentistsListQueryHandler : IRequestHandler<GetDentistsListQuery, PaginatedDTO<DentistListDTO>>
    {
        private readonly IDentistRepository repository;

        public GetDentistsListQueryHandler(IDentistRepository repository)
        {
            this.repository = repository;
        }

        public async Task<PaginatedDTO<DentistListDTO>> Handle(GetDentistsListQuery request)
        {
            var Dentists = await repository.GetFiltered(request);
            var totalAmountOfRecords = await repository.GetTotalNumberOfRecords();
            var DentistsDTO = Dentists.Select(Dentist => Dentist.ToDto()).ToList();

            var paginatedDTO = new PaginatedDTO<DentistListDTO>
            {
                Elements = DentistsDTO,
                TotalAmountOfRecords = totalAmountOfRecords
            };


            return paginatedDTO;
        }
    }

}
