using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Models;

namespace Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ShopContext context;

        public UserRepository(ShopContext context)
        {
            this.context = context;
        }

        public async Task<User> AddUser(User user)
        {
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
            return user;
        }

        public async Task<User> GetUserById(int id)
        {
            return await context.Users.FirstOrDefaultAsync(user => user.Id == id);
        }

        public async Task<User> LoginUser(LoginUser loginUser)
        {
            return await context.Users.FirstOrDefaultAsync(user => user.Email == loginUser.lemail && user.Password == loginUser.lpassword);
        }

        // Returns null when no user has this id. An empty password keeps the current one.
        public async Task<User> UpdateUserById(int id, User user)
        {
            User existingUser = await context.Users.FindAsync(id);
            if (existingUser == null)
                return null;

            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Email = user.Email;
            if (!string.IsNullOrWhiteSpace(user.Password))
                existingUser.Password = user.Password;

            await context.SaveChangesAsync();
            return existingUser;
        }
    }
}
