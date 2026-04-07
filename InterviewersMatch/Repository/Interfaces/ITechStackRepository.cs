using InterviewersMatch.Models;

namespace InterviewersMatch.Repository.Interfaces
{
    public interface ITechStackRepository
    {
        Task CreateTechStack(TechStack techStack);
        Task<IEnumerable<TechStack>> GetTechStacks();
    }
}