using InterviewersMatch.Models;
using InterviewersMatch.Models.ManyToMany;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace InterviewersMatch.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Language> Languages { get; set; }

        public DbSet<TechStack> TechStacks { get; set; }

        public DbSet<UserLanguage> UserLanguages { get; set; }
        public DbSet<UserTechStack> UserTechStacks { get; set; }

        public DbSet<AvailabilitySlot> AvailabilitySlots { get; set; }


        public DbSet<ApplicationUser> ApplicationUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserLanguage>()
                .HasKey(x => new { x.UserId, x.LanguageId });

            modelBuilder.Entity<UserTechStack>()
                .HasKey(x => new { x.UserId, x.TechStackId });
        }
    }
}
