using MediatR;

namespace application.commands.Library.command
{
    public record CreateLibraryCommand :IRequest<long>
    {
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? LibrarianName { get; set; }
    }
}
