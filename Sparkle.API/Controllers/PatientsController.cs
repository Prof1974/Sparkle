using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using Sparkle.API.DTOs.Patients;
using Sparkle.API.Utilities;
using Sparkle.Application.Features.Patients.Commands.CreatePatient;
using Sparkle.Application.Features.Patients.Commands.DeletePatient;
using Sparkle.Application.Features.Patients.Commands.UpdatePatient;
using Sparkle.Application.Features.Patients.Queries.GetPatientDetail;
using Sparkle.Application.Features.Patients.Queries.GetPatientList;
using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.API.Controllers
{
    [ApiController]
    [Route("api/patients")]
    public class PatientsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PatientsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<PatientListDTO>>> Get([FromQuery] GetPatientsListQuery query)
        {
            var result = await _mediator.Send(query);
            HttpContext.InsertPaginationInformationInHeader(result.TotalAmountOfRecords);
            return result.Elements;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PatientDetailDTO>> Get(Guid id)
        {
            var query = new GetPatientDetailQuery { Id = id };
            return await _mediator.Send(query);
        }


        [HttpPost]
        public async Task<IActionResult> Post(CreatePatientDTO createPatientDTO)
        {
            var command = new CreatePatientCommand
            {
                Name = createPatientDTO.Name,
                Email = createPatientDTO.Email
            };

            await _mediator.Send(command);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, UpdatePatientDTO updatePatientDTO)
        {
            var command = new UpdatePatientCommand
            {
                Id = id,
                Name = updatePatientDTO.Name,
                Email = updatePatientDTO.Email
            };
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeletePatientCommand { Id = id };
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
