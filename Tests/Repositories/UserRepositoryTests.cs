using Entities;
using Repositories;
using Repositories.Models;

namespace Tests.Repositories
{
    public class UserRepositoryTests
    {
        private readonly ShopContext context;
        private readonly UserRepository repository;

        public UserRepositoryTests()
        {
            context = TestShopContext.Create();
            context.Users.Add(new User { Id = 1, FirstName = "Dina", LastName = "Levi", Email = "dina@test.com", Password = "Kx9#vT2!mQp7Lw" });
            context.SaveChanges();
            repository = new UserRepository(context);
        }

        [Fact]
        public async Task AddUser_SavesUserAndReturnsItWithId()
        {
            var user = new User { FirstName = "Rina", LastName = "Cohen", Email = "rina@test.com", Password = "pass" };

            User createdUser = await repository.AddUser(user);

            Assert.NotEqual(0, createdUser.Id);
            Assert.NotNull(await context.Users.FindAsync(createdUser.Id));
        }

        [Fact]
        public async Task GetUserById_ReturnsUser()
        {
            User user = await repository.GetUserById(1);

            Assert.Equal("dina@test.com", user.Email);
        }

        [Fact]
        public async Task GetUserById_UnknownId_ReturnsNull()
        {
            Assert.Null(await repository.GetUserById(99));
        }

        [Fact]
        public async Task LoginUser_CorrectEmailAndPassword_ReturnsUser()
        {
            User user = await repository.LoginUser(new LoginUser { lemail = "dina@test.com", lpassword = "Kx9#vT2!mQp7Lw" });

            Assert.Equal(1, user.Id);
        }

        [Fact]
        public async Task LoginUser_WrongPassword_ReturnsNull()
        {
            Assert.Null(await repository.LoginUser(new LoginUser { lemail = "dina@test.com", lpassword = "wrong" }));
        }

        [Fact]
        public async Task UpdateUserById_UpdatesFields()
        {
            var changes = new User { FirstName = "Dina2", LastName = "Levi2", Email = "new@test.com", Password = "NewPass#2024xyz" };

            User updatedUser = await repository.UpdateUserById(1, changes);

            Assert.Equal("Dina2", updatedUser.FirstName);
            Assert.Equal("new@test.com", updatedUser.Email);
            Assert.Equal("NewPass#2024xyz", updatedUser.Password);
        }

        [Fact]
        public async Task UpdateUserById_EmptyPassword_KeepsCurrentPassword()
        {
            var changes = new User { FirstName = "Dina", LastName = "Levi", Email = "dina@test.com", Password = "" };

            User updatedUser = await repository.UpdateUserById(1, changes);

            Assert.Equal("Kx9#vT2!mQp7Lw", updatedUser.Password);
        }

        [Fact]
        public async Task UpdateUserById_UnknownId_ReturnsNull()
        {
            Assert.Null(await repository.UpdateUserById(99, new User()));
        }
    }
}
