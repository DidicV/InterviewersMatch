using InterviewersMatch.Models.ManyToMany;

namespace InterviewersMatch.Models
{
    public class TechStack
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<UserTechStack> Interviewers { get; set; }
    }
}
