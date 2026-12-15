using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Repositories.Models;
using Servicies;
using Web_API.Controllers;

namespace Tests.Controllers
{
    public class UsersControllerTests
    {
        private readonly Mock<IUserService> userService = new();
        private readonly UsersController controller;
        private readonly User dina = new() { Id = 1, FirstName = "Dina", LastName = "Levi", Email = "dina@test.com", Password = "secret" };

        public UsersControllerTests()
        {
            controller = new UsersController(userService.Object, TestMapper.Create());
        }

        [Fact]
        public async Task Get_ExistingUser_ReturnsOkWithUserDTO()
        {
            userService.Setup(service => service.GetUserById(1)).ReturnsAsync(dina);

            var result = await controller.Get(1);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(new UserDTO(1, "Dina", "Levi", "dina@test.com"), ok.Value);
        }

        [Fact]
        public async Task Get_UnknownUser_ReturnsNotFound()
        {
            userService.Setup(service => service.GetUserById(99)).ReturnsAsync((User)null!);

            var result = await controller.Get(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Post_ValidUser_ReturnsCreatedWithLocation()
        {
            userService.Setup(service => service.AddUser(dina)).ReturnsAsync(dina);

            var result = await controller.Post(dina);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(UsersController.Get), created.ActionName);
            Assert.Equal(1, created.RouteValues!["id"]);
            Assert.IsType<UserDTO>(created.Value);
        }

        [Fact]
        public async Task Post_WeakPassword_ReturnsBadRequest()
        {
            userService.Setup(service => service.AddUser(It.IsAny<User>())).ThrowsAsync(new WeakPasswordException());

            var result = await controller.Post(dina);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("the password is too weak", badRequest.Value);
        }

        [Fact]
        public async Task Login_CorrectDetails_ReturnsOkWithUserDTO()
        {
            var loginUser = new LoginUser { lemail = "dina@test.com", lpassword = "secret" };
            userService.Setup(service => service.LoginUser(loginUser)).ReturnsAsync(dina);

            var result = await controller.Login(loginUser);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.IsType<UserDTO>(ok.Value);
        }

        [Fact]
        public async Task Login_WrongDetails_ReturnsNotFound()
        {
            userService.Setup(service => service.LoginUser(It.IsAny<LoginUser>())).ReturnsAsync((User)null!);

            var result = await controller.Login(new LoginUser { lemail = "x", lpassword = "y" });

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Put_ExistingUser_ReturnsOkWithUpdatedUser()
        {
            userService.Setup(service => service.UpdateUserById(1, dina)).ReturnsAsync(dina);

            var result = await controller.Put(1, dina);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(1, ((UserDTO)ok.Value!).Id);
        }

        [Fact]
        public async Task Put_UnknownUser_ReturnsNotFound()
        {
            userService.Setup(service => service.UpdateUserById(99, dina)).ReturnsAsync((User)null!);

            var result = await controller.Put(99, dina);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Put_WeakPassword_ReturnsBadRequest()
        {
            userService.Setup(service => service.UpdateUserById(1, dina)).ThrowsAsync(new WeakPasswordException());

            var result = await controller.Put(1, dina);

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }
    }
}
