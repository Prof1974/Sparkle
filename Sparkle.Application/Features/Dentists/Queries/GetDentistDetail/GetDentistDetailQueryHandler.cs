using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Exceptions;
using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.Application.Features.Dentists.Queries.GetDentistDetail
{
    public class GetDentistDetailQueryHandler : IRequestHandler<GetDentistDetailQuery, DentistDetailDTO>
    {
        private readonly IDentistRepository repository;

        public GetDentistDetailQueryHandler(IDentistRepository repository)
        {
            this.repository = repository;
        }

        public async Task<DentistDetailDTO> Handle(GetDentistDetailQuery request)
        {
            var Dentist = await repository.GetById(request.Id);

            if (Dentist is null)
            {
                throw new NotFoundException();
            }

            return Dentist.ToDto();
        }
    }

}
