using InterviewersMatch.Models.ManyToMany;

namespace InterviewersMatch.Models
{
    public class Language
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<UserLanguage> Interviewers { get; set; }
    }
}
