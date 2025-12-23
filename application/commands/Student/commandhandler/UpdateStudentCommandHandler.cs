using application.commands.Student.command;
using domain.repositoryInterfaces;
using MediatR;

namespace application.commands.Student.commandhandler
{
    public  record UpdateStudentCommandHandler:IRequestHandler<UpdateStudentCommand,domain.entities.Student>
    {
        IStudentRepo _repo;
        public UpdateStudentCommandHandler(IStudentRepo repo)
        {
            
            _repo = repo;
        }

        public async Task<domain.entities.Student> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _repo.GetByIdAsync(request.StudentId);
            if (student == null) return null;

            student.FirstName = request.FirstName;
            student.LastName = request.LastName;
            student.Gender = request.Gender;
            student.DateOfBirth = request.DateOfBirth;
            student.Email = request.Email;
            student.BloodGroup = request.BloodGroup;
            student.CellNumber = request.CellNumber;

            await _repo.UpdateAsync(student);
            return student;
        }
    }
}
