using MediatR;

namespace application.commands.Education.command
{
    public record UpdateEducationCommand:IRequest<domain.entities.Education>
    {
        public long EducationId { get; set; }
        public string DegreeName { get; set; }
        public int StartingYear { get; set; }
        public int? EndingYear { get; set; }
        public string Institute { get; set; }
        public double ResultPercentage { get; set; }
        public bool Ongoing { get; set; }
    }
}
