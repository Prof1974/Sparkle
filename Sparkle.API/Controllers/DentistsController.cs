using Microsoft.AspNetCore.Mvc;
using Sparkle.API.DTOs.Dentists;
using Sparkle.API.Utilities;
using Sparkle.Application.Features.Dentists.Commands.CreateDentist;
using Sparkle.Application.Features.Dentists.Commands.DeleteDentist;
using Sparkle.Application.Features.Dentists.Commands.UpdateDentist;
using Sparkle.Application.Features.Dentists.Queries.GetDentistDetail;
using Sparkle.Application.Features.Dentists.Queries.GetDentistsList;
using Sparkle.Application.Utilities.Mediator;

namespace Sparkle.API.Controllers
{
    [ApiController]
    [Route("api/dentists")]
    public class DentistsController : ControllerBase
    {
        private readonly IMediator mediator;

        public DentistsController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<DentistListDTO>>> Get([FromQuery] GetDentistsListQuery query)
        {
            var result = await mediator.Send(query);
            HttpContext.InsertPaginationInformationInHeader(result.TotalAmountOfRecords);
            return result.Elements;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DentistDetailDTO>> Get(Guid id)
        {
            var query = new GetDentistDetailQuery { Id = id };
            return await mediator.Send(query);
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateDentistDTO createDentistDTO)
        {
            var command = new CreateDentistCommand
            {
                Name = createDentistDTO.Name,
                Email = createDentistDTO.Email
            };

            await mediator.Send(command);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, UpdateDentistDTO updateDentistDTO)
        {
            var command = new UpdateDentistCommand
            {
                Id = id,
                Name = updateDentistDTO.Name,
                Email = updateDentistDTO.Email
            };
            await mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteDentistCommand { Id = id };
            await mediator.Send(command);
            return NoContent();
        }
    }
}
