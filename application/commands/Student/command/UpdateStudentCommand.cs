using MediatR;

namespace application.commands.Student.command
{
    public record UpdateStudentCommand:IRequest<domain.entities.Student>
    {
        public long StudentId { get; set; }
        public String FirstName { get; set; }
        public String LastName { get; set; }
        public String Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public String Email { get; set; }
        public String BloodGroup { get; set; }
        public String CellNumber { get; set; }
    }
}
