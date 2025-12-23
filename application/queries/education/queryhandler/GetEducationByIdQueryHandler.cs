using application.queries.education.query;
using domain.entities;
using domain.repositoryInterfaces;
using MediatR;

namespace application.queries.education.queryhandler
{
    public class GetEducationByIdQueryHandler : IRequestHandler<GetEducationByIdQuery, domain.entities.Education>
    {
        IEducationRepo _repo;
        public GetEducationByIdQueryHandler(IEducationRepo repo)
        {
            _repo = repo;
        }
        public async Task<Education> Handle(GetEducationByIdQuery request, CancellationToken cancellationToken)
        {
            var education = await _repo.GetByIdAsync(request.EducationId);
            return education;

        }
    }
}
