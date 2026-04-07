using InterviewersMatch.Data;

namespace InterviewersMatch.Models.ManyToMany
{
    public class UserTechStack
    {
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public int TechStackId { get; set; }
        public TechStack TechStack { get; set; }
    }
}
