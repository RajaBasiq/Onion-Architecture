using domain.entities;
using Microsoft.EntityFrameworkCore;

namespace persistence.dbcontext
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Library> Libraries { get; set; }
        public DbSet<Hostel> Hostels { get; set; }
        public DbSet<Education> Educations { get; set; }
        public DbSet<Guardian> Guardians { get; set; }
        public DbSet<Student> Students { get; set; }

    }
}
