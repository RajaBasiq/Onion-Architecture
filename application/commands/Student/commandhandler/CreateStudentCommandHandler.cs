using application.commands.Student.command;
using domain.repositoryInterfaces;
using MediatR;

namespace application.commands.Student.commandhandler
{
    public record CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, domain.entities.Student>
    {
        IStudentRepo _repo;
        public CreateStudentCommandHandler(IStudentRepo repo)
        {
            _repo = repo;
        }
        public async Task<domain.entities.Student> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            domain.entities.Student student = new domain.entities.Student()
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Gender = request.Gender,
                DateOfBirth = request.DateOfBirth,
                Email = request.Email,
                BloodGroup = request.BloodGroup,
                CellNumber = request.CellNumber
            };
            await _repo.AddAsync(student);
            return student;
        }
    }
}
