using domain.entities;
using MediatR;

namespace application.queries.guardian.query
{
    public record GetAllGuardianQuery:IRequest<List<Guardian>>
    {
    }
}
