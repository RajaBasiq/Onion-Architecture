using application.commands.Education.command;
using application.queries.education.query;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace OICWithOnionArch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EducationController : ControllerBase
    {
        private readonly IMediator _mediator;
        public EducationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost, Route("Create")]
        public async Task<IActionResult> Create([FromBody] CreateEducationCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var education = await _mediator.Send(new GetEducationByIdQuery(id));
            if (education == null) return NotFound();
            return Ok(education);
        }
        [HttpPut, Route("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateEducationCommand command)
        {
            var education = await _mediator.Send(command);
            return Ok(education);
        }
        [HttpDelete, Route("{Id}")]
        public async Task<IActionResult> Delete(long Id)
        {
            var command = new DeleteEducationCommand(Id);
            var isDeleted = await _mediator.Send(command);
            return Ok(isDeleted);
        }

    }
}
