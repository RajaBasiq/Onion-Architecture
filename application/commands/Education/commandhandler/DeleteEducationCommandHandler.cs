using application.commands.Education.command;
using domain.repositoryInterfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.commands.Education.commandhandler
{
    public class DeleteEducationCommandHandler : IRequestHandler<DeleteEducationCommand, bool>
    {
        private readonly IEducationRepo _repo;

        public DeleteEducationCommandHandler(IEducationRepo repo)
        {
            _repo = repo;
        }
        public async Task<bool> Handle(DeleteEducationCommand request, CancellationToken cancellationToken)
        {
            var result = await _repo.DeleteAsync(request.EducationId);
            return result;
        }
    }
}
