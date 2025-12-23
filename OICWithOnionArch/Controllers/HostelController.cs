using application.commands.Hostel.command;
using application.commands.Library.command;
using application.queries.hostel.query;
using application.queries.library.query;
using domain.entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OICWithOnionArch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HostelController : ControllerBase
    {
        private readonly IMediator _mediator;
        public HostelController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost, Route("Create")]
        public async Task<IActionResult> Create([FromBody] CreateHostelCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetHostelById), new { id }, null);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetHostelById(int id)
        {
            var Hostel = await _mediator.Send(new GetHostelByIdQuery(id));
            if (Hostel == null) return NotFound();
            return Ok(Hostel);
        }
        [HttpPut, Route("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateHostelCommand command)
        {
            var updatedHostel = await _mediator.Send(command);
            return Ok(updatedHostel);
        }
        [HttpDelete, Route("{Id}")]
        public async Task<IActionResult> Delete(long Id)
        {
            var command = new DeleteHostelCommand(Id);
            var isDeleted = await _mediator.Send(command);
            return Ok(isDeleted);
        }
        [HttpGet, Route("GetAll")]
        public async Task<ActionResult<List<Hostel>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllHostelsQuery());
            return Ok(result);
        }
    }
}
