using domain.entities;
using MediatR;

namespace application.queries.library.query
{
    public record GetAllLibrariesQuery:IRequest<List<Library>>
    {
    }
}
