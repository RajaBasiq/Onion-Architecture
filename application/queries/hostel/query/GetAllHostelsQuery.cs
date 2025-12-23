using MediatR;

namespace application.queries.hostel.query
{
    public class GetAllHostelsQuery:IRequest<List<domain.entities.Hostel>>
    {
    }
}
