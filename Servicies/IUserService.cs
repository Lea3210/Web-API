using Entities;
using Repositories.Models;

namespace Servicies
{
    public interface IUserService
    {
        int CheckPassword(string password);
        bool IsStrongPassword(string password);
        Task<User> AddUser(User user);
        Task<User> GetUserById(int id);
        Task<User> LoginUser(LoginUser loginUser);
        Task<User> UpdateUserById(int id, User user);
    }
}
