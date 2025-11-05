using Microsoft.AspNetCore.Mvc;
using Sparkle.API.DTOs.DentalOffices;
using Sparkle.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using Sparkle.Application.Features.DentalOffices.Commands.DeleteDentalOffice;
using Sparkle.Application.Features.DentalOffices.Commands.UpdateDentalOffice;
using Sparkle.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail;
using Sparkle.Application.Features.DentalOffices.Queries.GetDentalOfficesList;
using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.API.Controllers
{
    [ApiController]
    [Route("api/dental-offices")]
    public class DentalOfficesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DentalOfficesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<DentalOfficesListDTO>>> Get()
        {
            var query = new GetDentalOfficesListQuery();
            var result = await _mediator.Send(query);
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DentalOfficeDetailDTO>> Get(Guid id)
        {
            var query = new GetDentalOfficeDetailQuery { Id = id };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateDentalOfficeDTO createDentalOfficeDTO)
        {
            var command = new CreateDentalOfficeCommand { Name = createDentalOfficeDTO.Name };
            await _mediator.Send(command);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, UpdateDentalOfficeDTO updateDentalOfficeDTO)
        {
            var command = new UpdateDentalOfficeCommand { Id = id,  Name = updateDentalOfficeDTO.Name };
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteDentalOfficeCommand { Id = id };
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
