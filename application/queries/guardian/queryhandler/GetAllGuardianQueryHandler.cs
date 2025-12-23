using application.queries.guardian.query;
using domain.entities;
using domain.repositoryInterfaces;
using MediatR;

namespace application.queries.guardian.queryhandler
{
    public class GetAllGuardianQueryHandler : IRequestHandler<GetAllGuardianQuery, List<domain.entities.Guardian>>
    {
        IGuardianRepo _repo;
        public GetAllGuardianQueryHandler(IGuardianRepo repo)
        {
            _repo = repo;
        }
        public async Task<List<Guardian>> Handle(GetAllGuardianQuery request, CancellationToken cancellationToken)
        {
            var guardians = await _repo.GetAllAsync();
            return guardians.ToList();
        }
    }
}
