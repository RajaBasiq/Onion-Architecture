using application.queries.student.query;
using domain.entities;
using domain.repositoryInterfaces;
using MediatR;

namespace application.queries.student.queryhandler
{
    public class GetAllStudentQueryHandler : IRequestHandler<GetAllStudentQuery, List<domain.entities.Student>>
    {
        IStudentRepo _repo;
        public GetAllStudentQueryHandler(IStudentRepo repo)
        {
            _repo = repo;
        }
        public async Task<List<Student>> Handle(GetAllStudentQuery request, CancellationToken cancellationToken)
        {
            var students = await _repo.GetAllAsync();
            return students.ToList();
        }
    }
}
