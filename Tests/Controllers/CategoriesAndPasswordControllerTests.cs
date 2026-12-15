using DTOs;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Repositories.Models;
using Servicies;
using Web_API.Controllers;

namespace Tests.Controllers
{
    public class CategoriesAndPasswordControllerTests
    {
        [Fact]
        public async Task Categories_Get_ReturnsCategoryDTOs()
        {
            var categoriesService = new Mock<ICategoriesServicies>();
            categoriesService.Setup(service => service.GetCategories())
                .ReturnsAsync([new Category { Id = 1, Name = "Books" }]);
            var controller = new CategoriesController(categoriesService.Object, TestMapper.Create());

            var result = await controller.Get();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var categories = Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value);
            Assert.Equal("Books", Assert.Single(categories).name);
        }

        [Fact]
        public void Password_Post_ReturnsScore()
        {
            var userService = new Mock<IUserService>();
            userService.Setup(service => service.CheckPassword("abc")).Returns(1);
            var controller = new PasswordController(userService.Object);

            var result = controller.Post("abc");

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(1, ok.Value);
        }
    }
}
