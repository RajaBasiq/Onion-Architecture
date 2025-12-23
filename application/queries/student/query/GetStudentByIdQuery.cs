using MediatR;

namespace application.queries.student.query
{
    public record GetStudentByIdQuery : IRequest<domain.entities.Student>
    {
        public long StudentId { get; }
        public GetStudentByIdQuery(long studentId)
        {
            StudentId = studentId;  
        }
    }
}
