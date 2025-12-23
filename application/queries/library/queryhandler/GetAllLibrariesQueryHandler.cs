using application.queries.library.query;
using domain.entities;
using domain.repositoryInterfaces;
using MediatR;

namespace application.queries.library.queryhandler
{
    public class GetAllLibrariesQueryHandler : IRequestHandler<GetAllLibrariesQuery, List<Library>>
    {
        private readonly ILibraryRepo _repo;
        public GetAllLibrariesQueryHandler(ILibraryRepo repo)
        {
            _repo = repo;
        }

        public async Task<List<Library>> Handle(GetAllLibrariesQuery query, CancellationToken cancellationToken)
        {
            var libraries=await _repo.GetAllAsync();
            return libraries.ToList();
        }
    }
}
