using application.commands.Hostel.command;
using domain.repositoryInterfaces;
using MediatR;

namespace application.commands.Hostel.commandhandler
{
    public class DeleteHostelCommandHandler : IRequestHandler<DeleteHostelCommand, bool>
    {
        IHostelRepo _repo;
        public DeleteHostelCommandHandler(IHostelRepo repo)
        {
            _repo = repo;
        }
        public async Task<bool> Handle(DeleteHostelCommand request, CancellationToken cancellationToken)
        {
            var result = await _repo.DeleteAsync(request.HostelId);
            return result;
        }
    }
}
