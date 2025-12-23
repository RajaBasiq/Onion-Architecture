using application.commands.Library.command;
using domain.repositoryInterfaces;
using MediatR;
using domain.entities;

namespace application.commands.Library.commandhandler
{
    public class CreateLibraryCommandHandler: IRequestHandler<CreateLibraryCommand, long>
    {
        private readonly ILibraryRepo _repo;
        public CreateLibraryCommandHandler(ILibraryRepo repo)
        {
            _repo = repo;
        }

        public async Task<long> Handle(CreateLibraryCommand command, CancellationToken cancellationToken)
        {
            var library = new domain.entities.Library
            {
                Name = command.Name,
                Address = command.Address,
                PhoneNumber = command.PhoneNumber,
                LibrarianName = command.LibrarianName
            };

            await _repo.AddAsync(library);
            return library.Id;
        }
    }
}
