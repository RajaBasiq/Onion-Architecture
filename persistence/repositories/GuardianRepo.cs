using domain.entities;
using domain.repositoryInterfaces;
using persistence.dbcontext;

namespace persistence.repositories
{
    public class GuardianRepo:BaseRepository<Guardian>,IGuardianRepo
    {
        public GuardianRepo(ApplicationDbContext context) : base(context) { }
    }
}
