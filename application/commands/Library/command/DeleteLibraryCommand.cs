using MediatR;

namespace application.commands.Library.command
{
    public record DeleteLibraryCommand :IRequest<bool>
    {
        public DeleteLibraryCommand(long libraryId)
        {
            LibraryId = libraryId;
        }

        public long LibraryId { get; }
    }
}
