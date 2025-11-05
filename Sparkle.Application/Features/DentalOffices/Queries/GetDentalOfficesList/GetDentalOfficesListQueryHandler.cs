using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Utilities.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Application.Features.DentalOffices.Queries.GetDentalOfficesList
{
    public class GetDentalOfficesListQueryHandler : IRequestHandler<GetDentalOfficesListQuery, List<DentalOfficesListDTO>>
    {
        private readonly IDentalOfficeRepository _repository;

        public GetDentalOfficesListQueryHandler(IDentalOfficeRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<DentalOfficesListDTO>> Handle(GetDentalOfficesListQuery request)
        {
            var dentalOffices = await _repository.GetAll();
            var dentalOfficesDTO = dentalOffices.Select(dentalOffice => dentalOffice.ToDTO()).ToList();
            return dentalOfficesDTO;
        }
    }
}
