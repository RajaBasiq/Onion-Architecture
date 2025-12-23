using MediatR;

namespace application.commands.Hostel.command
{
    public record DeleteHostelCommand:IRequest<bool>
    {
        public long HostelId { get; }
        public DeleteHostelCommand(long hostelId)
        {
            HostelId = hostelId;
        }
    }
}
