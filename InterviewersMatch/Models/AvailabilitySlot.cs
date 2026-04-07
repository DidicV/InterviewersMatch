using InterviewersMatch.Data;

namespace InterviewersMatch.Models
{
    public class AvailabilitySlot
    {
        public Guid Id { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public DateTime Start { get; set; }
        public DateTime End { get; set; }

        public bool IsBooked { get; set; }
    }
}
