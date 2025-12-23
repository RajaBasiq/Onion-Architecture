using domain.entities;
using domain.repositoryInterfaces;
using persistence.dbcontext;

namespace persistence.repositories
{
    public class EducationRepo:BaseRepository<Education>,IEducationRepo
    {
        public EducationRepo(ApplicationDbContext context) : base(context) { }
    }
}
