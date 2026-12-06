
using Repositories;
using Repositories.Models;


namespace Servicies
{
    public class UserService : IUserService
    {

        IUserRepository repo;

        public UserService(IUserRepository UserRepository)
        {
            repo = UserRepository;
        }

        //UserRepository repo=new UserRepository();

        public async Task<User >AddUser(User user1)
        {
            return await repo.AddUser(user1);
        }

        public async Task<User> GetUserById(int id)
        {
            return await repo.GetUserById(id);
        }

        public async Task<User> LoginUser(Entities.LoginUser user1)
        {
            return await repo.LoginUser(user1);
        }

        public async Task UpdateUserById(int id, User user1)
        {
           await repo.UpdateUserById(id, user1);
        }


        public int CheckPassword(string value)
        {
            int result = Zxcvbn.Core.EvaluatePassword(value).Score;
            return result;
        }
    }
}
