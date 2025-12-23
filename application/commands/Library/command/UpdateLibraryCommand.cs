using MediatR;

namespace application.commands.Library.command
{
    public record UpdateLibraryCommand:IRequest<domain.entities.Library>
    {
        public long LibraryId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string LibrarianName { get; set; }
    }
}
