
using Repositories.Models;

namespace Servicies
{
    public interface IUserService
    {
        
        int CheckPassword(string value);


        //User AddUser(User user1);
        Task<User> AddUser(User user);
        //User GetUserById(int id);
        Task<User> GetUserById(int id);
        //User LoginUser(LoginUser user1);
        Task<User> LoginUser(Entities.LoginUser user1);
        //void UpdateUserById(int id, User user1);
        Task UpdateUserById(int id, User user1);
    }
}