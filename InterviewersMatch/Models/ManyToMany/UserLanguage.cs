using InterviewersMatch.Data;

namespace InterviewersMatch.Models.ManyToMany
{
    public class UserLanguage
    {
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public int LanguageId { get; set; }
        public Language Language { get; set; }
    }
}
