using Entities;
using Repositories.Models;

namespace Repositories
{
    public interface IUserRepository
    {
        Task<User> AddUser(User user);
        Task<User> GetUserById(int id);
        Task<User> LoginUser(LoginUser loginUser);
        Task<User> UpdateUserById(int id, User user);
    }
}
