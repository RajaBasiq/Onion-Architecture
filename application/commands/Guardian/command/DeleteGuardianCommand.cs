using MediatR;

namespace application.commands.Guardian.command
{
    public record DeleteGuardianCommand:IRequest<bool>
    {
        public long GuardianId { get; }
        public DeleteGuardianCommand(long GuardianId)
        {
            this.GuardianId = GuardianId;
        }
    }
}
