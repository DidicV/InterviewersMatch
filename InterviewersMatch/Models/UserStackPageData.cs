using InterviewersMatch.Data;

namespace InterviewersMatch.Models
{
    public class UserStackPageData
    {
        public ApplicationUser? User { get; set; }
        public List<Language> AllLanguages { get; set; } = new();
        public List<TechStack> AllTechStacks { get; set; } = new();
    }
}
