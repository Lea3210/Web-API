using Entities;
using Microsoft.Extensions.Logging;
using Repositories;
using Repositories.Models;

namespace Servicies
{
    public class UserService : IUserService
    {
        // Lowest zxcvbn score (0-4) accepted for a new user's password.
        public const int MinPasswordScore = 3;

        private readonly IUserRepository userRepository;
        private readonly ILogger<UserService> logger;

        public UserService(IUserRepository userRepository, ILogger<UserService> logger)
        {
            this.userRepository = userRepository;
            this.logger = logger;
        }

        // Throws WeakPasswordException, without saving, when the password is too weak.
        public async Task<User> AddUser(User user)
        {
            if (!IsStrongPassword(user.Password))
            {
                logger.LogWarning("Registration rejected for {Email}: weak password", user.Email);
                throw new WeakPasswordException();
            }
            User createdUser = await userRepository.AddUser(user);
            logger.LogInformation("User {UserId} registered with {Email}", createdUser.Id, createdUser.Email);
            return createdUser;
        }

        public bool IsStrongPassword(string password)
        {
            return !string.IsNullOrEmpty(password) && CheckPassword(password) >= MinPasswordScore;
        }

        public async Task<User> GetUserById(int id)
        {
            return await userRepository.GetUserById(id);
        }

        public async Task<User> LoginUser(LoginUser loginUser)
        {
            User user = await userRepository.LoginUser(loginUser);
            if (user == null)
                logger.LogWarning("Failed login for {Email}", loginUser.lemail);
            else
                logger.LogInformation("User {UserId} logged in", user.Id);
            return user;
        }

        // An empty password keeps the current one; a new password must be strong, or WeakPasswordException is thrown.
        // Returns null when no user has this id.
        public async Task<User> UpdateUserById(int id, User user)
        {
            if (!string.IsNullOrEmpty(user.Password) && !IsStrongPassword(user.Password))
            {
                logger.LogWarning("Update of user {UserId} rejected: weak password", id);
                throw new WeakPasswordException();
            }
            User updatedUser = await userRepository.UpdateUserById(id, user);
            if (updatedUser != null)
                logger.LogInformation("User {UserId} updated", id);
            return updatedUser;
        }

        // Score from 0 (weak) to 4 (strong).
        public int CheckPassword(string password)
        {
            return Zxcvbn.Core.EvaluatePassword(password).Score;
        }
    }
}
