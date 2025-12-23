using application.commands.Hostel.command;
using domain.repositoryInterfaces;
using MediatR;

namespace application.commands.Hostel.commandhandler
{
    public class UpdateHostelCommandHandler : IRequestHandler<UpdateHostelCommand, domain.entities.Hostel>
    {
        private IHostelRepo _repo;
        public UpdateHostelCommandHandler(IHostelRepo repo)
        {
            _repo = repo;
        }
        public async Task<domain.entities.Hostel> Handle(UpdateHostelCommand request, CancellationToken cancellationToken)
        {
            var hostel = await _repo.GetByIdAsync(request.HostelId);
            if (hostel == null)
                throw new KeyNotFoundException($"Hostel with id {request.HostelId} not found.");

            hostel.Id = request.HostelId;
            hostel.Name = request.Name;
            hostel.Address = request.Address;
            hostel.PhoneNumber = request.PhoneNumber;
            hostel.WardenName = request.WardenName;
            hostel.Capacity = request.Capacity;

            var updatedHostel = await _repo.UpdateAsync(hostel);
            return updatedHostel;
        }
    }
}
