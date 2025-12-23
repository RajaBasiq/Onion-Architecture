using domain.entities;
using MediatR;

namespace application.queries.guardian.query
{
    public record GetGuardianByIdQuery:IRequest<Guardian>
    {
        public long GuardianId { get; }
        public GetGuardianByIdQuery(long guardianId)
        {
            
            GuardianId = guardianId;
        }
    }
}
