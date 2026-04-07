using InterviewersMatch.Data;

namespace InterviewersMatch.Repository.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<ApplicationUser>> GetUsers();
    }
}