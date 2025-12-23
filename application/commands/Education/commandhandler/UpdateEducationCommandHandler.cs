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
    public class UpdateEducationCommandHandler : IRequestHandler<UpdateEducationCommand, domain.entities.Education>
    {
        IEducationRepo _repo;
        public UpdateEducationCommandHandler(IEducationRepo repo)
        {
            _repo=repo;
        }
        public async Task<domain.entities.Education> Handle(UpdateEducationCommand request, CancellationToken cancellationToken)
        {
            var education = await _repo.GetByIdAsync(request.EducationId);
            if (education == null)
                throw new KeyNotFoundException($"Education with id {request.EducationId} not found.");

            education.DegreeName = request.DegreeName;
            education.StartingYear = request.StartingYear;
            education.EndingYear = request.EndingYear;
            education.Institute = request.Institute;
            education.ResultPercentage = request.ResultPercentage;
            education.Ongoing = request.Ongoing;

            var result = await _repo.UpdateAsync(education);
            return result;
        }
    }
}
