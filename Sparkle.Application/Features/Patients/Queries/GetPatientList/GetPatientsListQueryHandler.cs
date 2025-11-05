using Sparkle.Application.Contracts.Repositories;
using Sparkle.Application.Utilities.Common;
using Sparkle.Application.Utilities.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Application.Features.Patients.Queries.GetPatientList
{
    public class GetPatientsListQueryHandler : IRequestHandler<GetPatientsListQuery, PaginatedDTO<PatientListDTO>>
    {
        private readonly IPatientRepository _repository;

        public GetPatientsListQueryHandler(IPatientRepository repository)
        {
            _repository = repository;
        }

        public async Task<PaginatedDTO<PatientListDTO>> Handle(GetPatientsListQuery request)
        {
            var patients = await _repository.GetFiltered(request);
            var totalNumberOfRecords = await _repository.GetTotalNumberOfRecords();
            var patientsDTO = patients.Select(patient => patient.ToDto()).ToList();

            var paginatedDTO = new PaginatedDTO<PatientListDTO>
            {
                Elements = patientsDTO,
                TotalAmountOfRecords = totalNumberOfRecords,
            };

            return paginatedDTO;
        }
    }
}
