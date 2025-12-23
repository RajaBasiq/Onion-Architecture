using application.commands.Hostel.command;
using domain.repositoryInterfaces;
using MediatR;

namespace application.commands.Hostel.commandhandler
{
    public class CreateHostelCommandHandler : IRequestHandler<CreateHostelCommand, domain.entities.Hostel>
    {
        private readonly IHostelRepo _repo;
        public CreateHostelCommandHandler(IHostelRepo repo)
        {
            _repo = repo;
        }

        public async Task<domain.entities.Hostel> Handle(CreateHostelCommand request, CancellationToken cancellationToken)
        {
            var hostel = new domain.entities.Hostel
            {
                Name = request.Name,
                Address = request.Address,
                PhoneNumber = request.PhoneNumber,
                WardenName = request.WardenName,
                Capacity = request.Capacity
            };

            var result=await _repo.AddAsync(hostel);
            return result;
        }
    }
}
