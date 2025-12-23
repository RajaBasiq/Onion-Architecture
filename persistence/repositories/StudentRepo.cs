using domain.entities;
using domain.repositoryInterfaces;
using persistence.dbcontext;

namespace persistence.repositories
{
    public class StudentRepo:BaseRepository<Student>,IStudentRepo
    {
        public StudentRepo(ApplicationDbContext context):base(context)
        {
        }
    }
}
