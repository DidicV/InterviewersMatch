using InterviewersMatch.Data;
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
    }
}
