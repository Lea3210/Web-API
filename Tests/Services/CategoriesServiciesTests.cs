using Moq;
using Repositories;
using Repositories.Models;
using Servicies;

namespace Tests.Services
{
    public class CategoriesServiciesTests
    {
        [Fact]
        public async Task GetCategories_ReturnsRepositoryResult()
        {
            var categoriesRepository = new Mock<ICateroriesRepository>();
            var categories = new List<Category> { new Category { Id = 1, Name = "Books" } };
            categoriesRepository.Setup(repository => repository.GetCategories()).ReturnsAsync(categories);
            var service = new CategoriesServicies(categoriesRepository.Object);

            var result = await service.GetCategories();

            Assert.Same(categories, result);
        }
    }
}
