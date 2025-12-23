using application.queries.hostel.query;
using domain.entities;
using domain.repositoryInterfaces;
using MediatR;

namespace application.queries.hostel.queryhandler
{
    public class GetHostelByIdQueryHandler : IRequestHandler<GetHostelByIdQuery, Hostel>
    {
        private readonly IHostelRepo _repo;

        public GetHostelByIdQueryHandler(IHostelRepo repo)
        {
            _repo= repo;
        }
        public async Task<Hostel> Handle(GetHostelByIdQuery request, CancellationToken cancellationToken)
        {
            var hostel = await _repo.GetByIdAsync(request.HostelId);
            return hostel;
        }
    }
}
