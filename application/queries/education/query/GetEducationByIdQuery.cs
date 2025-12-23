using domain.entities;
using MediatR;

namespace application.queries.education.query
{
    public record GetEducationByIdQuery:IRequest<Education>
    {
        public long EducationId { get; init; }

        public GetEducationByIdQuery(long educationId)
        {
            EducationId = educationId;
        }
    }
}
