using application.commands.Library.command;
using domain.repositoryInterfaces;
using MediatR;

namespace application.commands.Library.commandhandler
{
    public class UpdateLibraryCommandHandler : IRequestHandler<UpdateLibraryCommand, domain.entities.Library>
    {
        private ILibraryRepo _repo;
        public UpdateLibraryCommandHandler(ILibraryRepo repo)
        {
            _repo = repo;
        }
        public async Task<domain.entities.Library> Handle(UpdateLibraryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var library = await _repo.GetByIdAsync(request.LibraryId);
                if (library == null)
                    throw new KeyNotFoundException($"Library with id {request.LibraryId} not found.");

                library.Name = request.Name;
                library.Address = request.Address;
                library.PhoneNumber = request.PhoneNumber;
                library.LibrarianName = request.LibrarianName;

                var updatedLibray = await _repo.UpdateAsync(library);
                return updatedLibray;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
