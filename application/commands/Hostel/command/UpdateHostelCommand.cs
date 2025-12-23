using MediatR;

namespace application.commands.Hostel.command
{
    public class UpdateHostelCommand:IRequest<domain.entities.Hostel>
    {
        public long HostelId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string WardenName { get; set; }
        public int Capacity { get; set; }
    }
}
