using MediatR;

namespace application.commands.Student.command
{
    public record DeleteStudentCommand :IRequest<bool>
    {
        public long StudentId { get; }
        public DeleteStudentCommand(long studentId)
        {
            StudentId = studentId;
        }
    }
}
