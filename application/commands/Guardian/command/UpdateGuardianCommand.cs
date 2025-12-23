using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.commands.Guardian.command
{
    public class UpdateGuardianCommand :IRequest<domain.entities.Guardian>
    {
        public  long GuardianId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Relationship { get; set; }
        public string Email { get; set; }
        public string CellNumber { get; set; }
    }
}
