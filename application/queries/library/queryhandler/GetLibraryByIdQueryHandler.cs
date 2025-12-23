using application.queries.library.query;
using domain.entities;
using domain.repositoryInterfaces;
using MediatR;

namespace application.queries.library.queryhandler
{
    public class GetLibraryByIdQueryHandler : IRequestHandler<GetLibraryByIdQuery, Library>
    {
        private readonly ILibraryRepo _repo;
        public GetLibraryByIdQueryHandler(ILibraryRepo repo)
        {
            _repo = repo;
        }

        public async Task<Library> Handle(GetLibraryByIdQuery query, CancellationToken cancellationToken)
        {
            return await _repo.GetByIdAsync(query.LibraryId);
        }
    }
}
