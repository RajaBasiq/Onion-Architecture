using application.commands.Library.command;
using domain.repositoryInterfaces;
using MediatR;

namespace application.commands.Library.commandhandler
{
    public class DeleteLibraryCommandHandler : IRequestHandler<DeleteLibraryCommand, bool>
    {
        private readonly ILibraryRepo _repo;
        public DeleteLibraryCommandHandler(ILibraryRepo repo)
        {
            _repo = repo;
        }
        public async Task<bool> Handle(DeleteLibraryCommand command, CancellationToken cancellationToken)
        {
            var result=await _repo.DeleteAsync(command.LibraryId);
            return result;
        }
    }
}
