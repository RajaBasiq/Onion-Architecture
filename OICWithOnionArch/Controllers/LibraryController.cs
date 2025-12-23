using application.commands.Library.command;
using application.queries;
using application.queries.library.query;
using domain.entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OICWithOnionArch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibraryController : ControllerBase
    {
        private readonly IMediator _mediator;
        public LibraryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost,Route("Create")]
        public async Task<IActionResult> Create([FromBody] CreateLibraryCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetLibraryById), new { id }, null);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLibraryById(int id)
        {
            var library = await _mediator.Send(new GetLibraryByIdQuery(id));
            if (library == null) return NotFound();
            return Ok(library);
        }
        [HttpPut, Route("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateLibraryCommand command)
        {
            var updatedLibrary = await _mediator.Send(command);
            return Ok(updatedLibrary);
        }
        [HttpDelete, Route("{Id}")]
        public async Task<IActionResult> Delete(long Id)
        {
            var command = new DeleteLibraryCommand(Id);
            var isDeleted = await _mediator.Send(command);
            return Ok(isDeleted);
        }
        [HttpGet,Route("GetAll")]
        public async Task<ActionResult<List<Library>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllLibrariesQuery());
            return Ok(result);
        }
    }
}
