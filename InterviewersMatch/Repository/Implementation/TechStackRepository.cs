using InterviewersMatch.Data;
using InterviewersMatch.Models;
using InterviewersMatch.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InterviewersMatch.Repository.Implementation
{
    public class TechStackRepository : ITechStackRepository
    {
        private readonly ApplicationDbContext _context;
        public TechStackRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<TechStack>> GetTechStacks()
        {
            return await _context.TechStacks.AsNoTracking().ToListAsync();
        }

        public async Task CreateTechStack(TechStack techStack)
        {
            await _context.AddAsync(techStack);
            await _context.SaveChangesAsync();
        }
    }
}
