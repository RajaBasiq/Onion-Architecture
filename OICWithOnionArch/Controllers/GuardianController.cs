using application.commands.Guardian.command;
using application.commands.Guardian.commandhandler;
using application.commands.Hostel.command;
using application.queries.guardian.query;
using application.queries.hostel.query;
using domain.entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OICWithOnionArch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuardianController : ControllerBase
    {
        private readonly IMediator _mediator;
        public GuardianController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost, Route("Create")]
        public async Task<IActionResult> Create([FromBody] CreateGuardianCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetGuardianById(int id)
        {
            var Guardian = await _mediator.Send(new GetGuardianByIdQuery(id));
            if (Guardian == null) return NotFound();
            return Ok(Guardian);
        }
        [HttpPut, Route("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateGuardianCommand command)
        {
            var updatedGuardian = await _mediator.Send(command);
            return Ok(updatedGuardian);
        }
        [HttpDelete, Route("{Id}")]
        public async Task<IActionResult> Delete(long Id)
        {
            var command = new DeleteGuardianCommand(Id);
            var isDeleted = await _mediator.Send(command);
            return Ok(isDeleted);
        }
        [HttpGet, Route("GetAll")]
        public async Task<ActionResult<List<Guardian>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllGuardianQuery());
            return Ok(result);
        }

    }
}
