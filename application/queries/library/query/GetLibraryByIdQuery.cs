using domain.entities;
using MediatR;

namespace application.queries.library.query
{
    public record GetLibraryByIdQuery : IRequest<Library>
    {
        public long LibraryId { get; }

        public GetLibraryByIdQuery(long libraryId)
        {
            LibraryId = libraryId;
        }
    }
}
