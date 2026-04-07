using InterviewersMatch.Models;

namespace InterviewersMatch.Repository.Interfaces
{
    public interface ILanguageRepository
    {
        Task CreateLanguage(Language language);
        Task<IEnumerable<Language>> GetLanguages();
    }
}