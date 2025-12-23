using domain.entities;
using MediatR;

namespace application.queries.hostel.query
{
    public record GetHostelByIdQuery :IRequest<Hostel>
    {
        public long HostelId { get; }
        public GetHostelByIdQuery(long id)
        {
             HostelId=id;
        }
    }
}
