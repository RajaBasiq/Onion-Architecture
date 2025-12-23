using application.commands.Guardian.command;
using domain.repositoryInterfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.commands.Guardian.commandhandler
{
    public class UpdateGuardianCommandHandler : IRequestHandler<UpdateGuardianCommand, domain.entities.Guardian>
    {
        IGuardianRepo _repo;
        public UpdateGuardianCommandHandler(IGuardianRepo repo)
        {
            _repo = repo;
        }
        async Task<domain.entities.Guardian> IRequestHandler<UpdateGuardianCommand, domain.entities.Guardian>.Handle(UpdateGuardianCommand request, CancellationToken cancellationToken)
        {
            var guardian = await _repo.GetByIdAsync(request.GuardianId);
            if (guardian == null)
            {
                throw new Exception("Guardian not found");
            }
            guardian.FirstName = request.FirstName;
            guardian.LastName = request.LastName;
            guardian.Relationship = request.Relationship;
            guardian.Email = request.Email;
            guardian.CellNumber = request.CellNumber;
            await _repo.UpdateAsync(guardian);
            return guardian;
        }
    }
}
