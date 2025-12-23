using application.commands.Student.command;
using domain.repositoryInterfaces;
using MediatR;

namespace application.commands.Student.commandhandler
{
    public record DeleteStudentCommandHandler :IRequestHandler<DeleteStudentCommand,bool>
    {
        IStudentRepo _repo;
        public DeleteStudentCommandHandler(IStudentRepo repo)
        {
            _repo = repo;
        }

        public async Task<bool> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            var studentDeleted = await _repo.DeleteAsync(request.StudentId);
            return studentDeleted;
        }
    }
}
