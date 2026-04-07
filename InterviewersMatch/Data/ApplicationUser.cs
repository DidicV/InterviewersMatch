using InterviewersMatch.Models;
using InterviewersMatch.Models.Enums;
using InterviewersMatch.Models.ManyToMany;
using Microsoft.AspNetCore.Identity;

namespace InterviewersMatch.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }

        public Grade Grade { get; set; }

        public ICollection<UserLanguage> Languages { get; set; } = new List<UserLanguage>();
        public ICollection<UserTechStack> TechStacks { get; set; } = new List<UserTechStack>();
        public ICollection<AvailabilitySlot> AvailabilitySlots { get; set; } = new List<AvailabilitySlot>();
    }

}
