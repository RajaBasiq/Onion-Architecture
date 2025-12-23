using domain.entities;
using domain.repositoryInterfaces;
using persistence.dbcontext;

namespace persistence.repositories
{
    public class LibraryRepo:BaseRepository<Library>,ILibraryRepo
    {
        public LibraryRepo(ApplicationDbContext context) : base(context) { }

    }
}
