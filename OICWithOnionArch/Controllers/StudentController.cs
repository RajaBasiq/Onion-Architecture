using application.commands.Student.command;
using application.queries.student.query;
using domain.entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace OICWithOnionArch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IMediator _mediator;
        public StudentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost, Route("Create")]
        public async Task<IActionResult> Create([FromBody] CreateStudentCommand command)
        {
            var student = await _mediator.Send(command);
            return Ok(student);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            var student = await _mediator.Send(new GetStudentByIdQuery(id));
            if (student == null) return NotFound();
            return Ok(student);
        }
        [HttpPut, Route("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateStudentCommand command)
        {
            var updatedStudent = await _mediator.Send(command);
            return Ok(updatedStudent);
        }
        [HttpDelete, Route("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var command = new DeleteStudentCommand(id);
            var isDeleted = await _mediator.Send(command);
            return Ok(isDeleted);
        }
        [HttpGet, Route("GetAll")]
        public async Task<ActionResult<List<Student>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllStudentQuery());
            return Ok(result);
        }

    }
}
