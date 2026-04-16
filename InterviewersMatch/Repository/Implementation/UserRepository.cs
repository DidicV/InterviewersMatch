using InterviewersMatch.Data;
using InterviewersMatch.Models;
using InterviewersMatch.Models.ManyToMany;
using InterviewersMatch.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InterviewersMatch.Repository.Implementation
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ApplicationUser>> GetUsers()
        {
            return await _context.ApplicationUsers.AsNoTracking().ToListAsync();
        }

        public async Task<UserStackPageData> GetUserStackPageDataAsync(string userId)
        {
            var user = await _context.Users
                .Include(u => u.Languages)
                .Include(u => u.TechStacks)
                .FirstOrDefaultAsync(u => u.Id == userId);

            var allLanguages = await _context.Languages
                .OrderBy(x => x.Name)
                .ToListAsync();

            var allTechStacks = await _context.TechStacks
                .OrderBy(x => x.Name)
                .ToListAsync();

            return new UserStackPageData
            {
                User = user,
                AllLanguages = allLanguages,
                AllTechStacks = allTechStacks
            };
        }

        public async Task UpdateUserStackAsync(string userId, int grade, List<int> languageIds, List<int> techStackIds)
        {
            var user = await _context.Users
                .Include(u => u.Languages)
                .Include(u => u.TechStacks)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user is null)
            {
                throw new Exception("User not found.");
            }

            user.Grade = (Models.Enums.Grade)grade;

            user.Languages.Clear();
            foreach (var languageId in languageIds.Distinct())
            {
                user.Languages.Add(new UserLanguage
                {
                    UserId = userId,
                    LanguageId = languageId
                });
            }

            user.TechStacks.Clear();
            foreach (var techStackId in techStackIds.Distinct())
            {
                user.TechStacks.Add(new UserTechStack
                {
                    UserId = userId,
                    TechStackId = techStackId
                });
            }

            await _context.SaveChangesAsync();
        }
    }
}
