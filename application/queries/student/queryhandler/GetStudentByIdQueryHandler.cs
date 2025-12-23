using application.queries.student.query;
using domain.entities;
using domain.repositoryInterfaces;
using MediatR;

namespace application.queries.student.queryhandler
{
    public record GetStudentByIdQueryHandler : IRequestHandler<GetStudentByIdQuery, domain.entities.Student>
    {
        IStudentRepo _repo;
        public GetStudentByIdQueryHandler(IStudentRepo repo)
        {
            _repo = repo;
        }
        public async Task<Student> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            var student = await _repo.GetByIdAsync(request.StudentId);
            return student;
        }
    }
}
