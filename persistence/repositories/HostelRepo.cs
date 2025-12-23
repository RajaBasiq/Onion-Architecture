using domain.entities;
using domain.repositoryInterfaces;
using persistence.dbcontext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace persistence.repositories
{
    public class HostelRepo: BaseRepository<Hostel>, IHostelRepo
    {
        public HostelRepo(ApplicationDbContext context) : base(context) { }

    }
}
