using InterviewersMatch.Data;
using InterviewersMatch.Models;
using InterviewersMatch.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InterviewersMatch.Repository.Implementation
{
    public class LanguageRepository : ILanguageRepository
    {
        private readonly ApplicationDbContext _context;
        public LanguageRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<Language>> GetLanguages()
        {
            return await _context.Languages.AsNoTracking().ToListAsync();
        }

        public async Task CreateLanguage(Language language)
        {
            await _context.AddAsync(language);
            await _context.SaveChangesAsync();
        }
    }
}
