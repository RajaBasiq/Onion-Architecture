using application.commands.Guardian.command;
using domain.repositoryInterfaces;
using MediatR;

namespace application.commands.Guardian.commandhandler
{
    public class DeleteGuardianCommandHandler : IRequestHandler<DeleteGuardianCommand, bool>
    {
        IGuardianRepo _repo;
        public DeleteGuardianCommandHandler(IGuardianRepo repo)
        {
            _repo = repo;
        }
        public async Task<bool> Handle(DeleteGuardianCommand request, CancellationToken cancellationToken)
        {
            return await _repo.DeleteAsync(request.GuardianId);
        }
    }
}
