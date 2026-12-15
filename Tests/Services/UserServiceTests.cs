using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Repositories;
using Repositories.Models;
using Servicies;

namespace Tests.Services
{
    public class UserServiceTests
    {
        private const string StrongPassword = "Kx9#vT2!mQp7Lw";
        private const string WeakPassword = "123";

        private readonly Mock<IUserRepository> userRepository = new();
        private readonly UserService service;

        public UserServiceTests()
        {
            service = new UserService(userRepository.Object, NullLogger<UserService>.Instance);
        }

        [Fact]
        public async Task AddUser_StrongPassword_SavesUser()
        {
            var user = new User { Email = "a@test.com", Password = StrongPassword };
            userRepository.Setup(repository => repository.AddUser(user)).ReturnsAsync(user);

            User createdUser = await service.AddUser(user);

            Assert.Same(user, createdUser);
            userRepository.Verify(repository => repository.AddUser(user), Times.Once);
        }

        [Theory]
        [InlineData(WeakPassword)]
        [InlineData("")]
        [InlineData(null)]
        public async Task AddUser_WeakOrEmptyPassword_ThrowsAndDoesNotSave(string? password)
        {
            var user = new User { Email = "a@test.com", Password = password };

            await Assert.ThrowsAsync<WeakPasswordException>(() => service.AddUser(user));
            userRepository.Verify(repository => repository.AddUser(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task UpdateUserById_WeakNewPassword_ThrowsAndDoesNotSave()
        {
            var user = new User { Password = WeakPassword };

            await Assert.ThrowsAsync<WeakPasswordException>(() => service.UpdateUserById(1, user));
            userRepository.Verify(repository => repository.UpdateUserById(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task UpdateUserById_EmptyPassword_SavesWithoutCheckingStrength()
        {
            var user = new User { FirstName = "Dina", Password = "" };
            userRepository.Setup(repository => repository.UpdateUserById(1, user)).ReturnsAsync(user);

            User updatedUser = await service.UpdateUserById(1, user);

            Assert.Same(user, updatedUser);
        }

        [Fact]
        public async Task UpdateUserById_UnknownUser_ReturnsNull()
        {
            var user = new User { Password = StrongPassword };
            userRepository.Setup(repository => repository.UpdateUserById(99, user)).ReturnsAsync((User)null!);

            Assert.Null(await service.UpdateUserById(99, user));
        }

        [Fact]
        public async Task GetUserById_ReturnsRepositoryResult()
        {
            var user = new User { Id = 1 };
            userRepository.Setup(repository => repository.GetUserById(1)).ReturnsAsync(user);

            Assert.Same(user, await service.GetUserById(1));
        }

        [Fact]
        public async Task LoginUser_ReturnsRepositoryResult()
        {
            var loginUser = new Entities.LoginUser { lemail = "a@test.com", lpassword = StrongPassword };
            var user = new User { Id = 1 };
            userRepository.Setup(repository => repository.LoginUser(loginUser)).ReturnsAsync(user);

            Assert.Same(user, await service.LoginUser(loginUser));
        }

        [Theory]
        [InlineData(StrongPassword, true)]
        [InlineData(WeakPassword, false)]
        [InlineData("", false)]
        public void IsStrongPassword_ChecksScoreAgainstMinimum(string password, bool expected)
        {
            Assert.Equal(expected, service.IsStrongPassword(password));
        }

        [Fact]
        public void CheckPassword_ReturnsScoreBetween0And4()
        {
            Assert.InRange(service.CheckPassword(StrongPassword), UserService.MinPasswordScore, 4);
            Assert.InRange(service.CheckPassword(WeakPassword), 0, UserService.MinPasswordScore - 1);
        }
    }
}
