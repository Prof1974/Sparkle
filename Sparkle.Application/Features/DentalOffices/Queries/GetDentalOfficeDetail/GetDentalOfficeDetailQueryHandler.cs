using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Exceptions;
using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail
{
    public class GetDentalOfficeDetailQueryHandler : IRequestHandler<GetDentalOfficeDetailQuery, DentalOfficeDetailDTO>
    {
        private readonly IDentalOfficeRepository _repository;

        public GetDentalOfficeDetailQueryHandler(IDentalOfficeRepository repository)
        {
            _repository = repository;
        }

        public async Task<DentalOfficeDetailDTO> Handle(GetDentalOfficeDetailQuery request)
        {
            var dentalOffice = await _repository.GetById(request.Id);

            return dentalOffice is null ? throw new NotFoundException() : dentalOffice.ToDTO();
        }
    }
}
