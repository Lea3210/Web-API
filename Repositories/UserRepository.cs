
using Microsoft.EntityFrameworkCore;
using Repositories.Models;
using System.Text.Json;


namespace Repositories
{
    public class UserRepository : IUserRepository
    {
        ShopContext _context;


        public UserRepository(ShopContext context)
        {
            _context = context;
        }

        // static string filePath = "M:\\API\\Web-API\\Repositories\\file.txt";
        public async Task<User> AddUser(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;

        }

        public async Task<User> GetUserById(int id)
        {
           return await _context.Users.FirstOrDefaultAsync(u =>  u.Id == id);
            
        }


        public async Task<User> LoginUser(Entities.LoginUser user1)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == user1.lemail && u.Password == user1.lpassword);
           
        }



        public async Task UpdateUserById(int id, User user1)
        {
            _context.Users.Update(user1);
            await _context.SaveChangesAsync();
        }

    }
}
