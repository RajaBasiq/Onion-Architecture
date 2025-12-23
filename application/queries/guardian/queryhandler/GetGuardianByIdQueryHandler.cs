using application.queries.guardian.query;
using domain.entities;
using domain.repositoryInterfaces;
using MediatR;

namespace application.queries.guardian.queryhandler
{
    public class GetGuardianByIdQueryHandler : IRequestHandler<GetGuardianByIdQuery, domain.entities.Guardian>
    {
        IGuardianRepo _repo;
        public GetGuardianByIdQueryHandler(IGuardianRepo repo)
        {
            _repo = repo;
        }

        public async Task<Guardian> Handle(GetGuardianByIdQuery request, CancellationToken cancellationToken)
        {
            var guardian = await _repo.GetByIdAsync(request.GuardianId);
            return guardian;
        }
    }
}
