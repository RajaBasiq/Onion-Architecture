using application.queries.hostel.query;
using domain.entities;
using domain.repositoryInterfaces;
using MediatR;

namespace application.queries.hostel.queryhandler
{
    public class GetAllHostelQueryHandler : IRequestHandler<GetAllHostelsQuery, List<domain.entities.Hostel>>
    {
        IHostelRepo _repo;
        public GetAllHostelQueryHandler(IHostelRepo repo)
        {
            _repo = repo;
        }
        public async Task<List<Hostel>> Handle(GetAllHostelsQuery request, CancellationToken cancellationToken)
        {
            var hostels = await _repo.GetAllAsync();
            return hostels.ToList();    
        }
    }
}
