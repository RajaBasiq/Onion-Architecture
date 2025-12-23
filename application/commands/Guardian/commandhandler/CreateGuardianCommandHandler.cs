using application.commands.Guardian.command;
using domain.repositoryInterfaces;
using MediatR;

namespace application.commands.Guardian.commandhandler
{
    public class CreateGuardianCommandHandler : IRequestHandler<CreateGuardianCommand, domain.entities.Guardian>
    {
        IGuardianRepo _repo;
        public CreateGuardianCommandHandler(IGuardianRepo repo) 
        {
            _repo= repo;
        }
        public async Task<domain.entities.Guardian> Handle(CreateGuardianCommand request, CancellationToken cancellationToken)
        {
            var guardian = new domain.entities.Guardian
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Relationship = request.Relationship,
                Email = request.Email,
                CellNumber = request.CellNumber
            };
            await _repo.AddAsync(guardian);
            return guardian;
        }
    }
}
