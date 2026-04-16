using InterviewersMatch.Data;
using InterviewersMatch.Models;
using InterviewersMatch.Models.Enums;

namespace InterviewersMatch.Repository.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<ApplicationUser>> GetUsers();

        Task<UserStackPageData> GetUserStackPageDataAsync(string userId);
        Task UpdateUserStackAsync(string userId, int grade, List<int> languageIds, List<int> techStackIds);
    }
}