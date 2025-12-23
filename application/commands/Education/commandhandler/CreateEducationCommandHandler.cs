using application.commands.Education.command;
using domain.repositoryInterfaces;
using MediatR;

namespace application.commands.Education.commandhandler
{
    public class CreateEducationCommandHandler : IRequestHandler<CreateEducationCommand, domain.entities.Education>
    {
        private readonly IEducationRepo _repo;
        public CreateEducationCommandHandler(IEducationRepo repo)
        {
            _repo = repo;
        }

        public async Task<domain.entities.Education> Handle(CreateEducationCommand request, CancellationToken cancellationToken)
        {
            var education = new domain.entities.Education
            {
                DegreeName = request.DegreeName,
                StartingYear = request.StartingYear,
                EndingYear = request.EndingYear,
                Institute = request.Institute,
                ResultPercentage = request.ResultPercentage,
                Ongoing = request.Ongoing
            };

            var result = await _repo.AddAsync(education);
            return result;

        }
    }
}
