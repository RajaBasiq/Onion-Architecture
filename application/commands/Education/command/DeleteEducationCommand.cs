using MediatR;

namespace application.commands.Education.command
{
    public class DeleteEducationCommand:IRequest<bool>
    {
        public long EducationId { get; set; }
        public DeleteEducationCommand(long educationId)
        {
            EducationId = educationId;
        }
    }
}
