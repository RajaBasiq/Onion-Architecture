using domain.entities;
using MediatR;

namespace application.queries.student.query
{
    public record GetAllStudentQuery: IRequest<List<Student>>
    {
    }
}
