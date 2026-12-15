using Repositories;
using Repositories.Models;

namespace Tests.Repositories
{
    public class CateroriesRepositoryTests
    {
        [Fact]
        public async Task GetCategories_ReturnsAllCategories()
        {
            ShopContext context = TestShopContext.Create();
            context.Categories.AddRange(new Category { Id = 1, Name = "Books" }, new Category { Id = 2, Name = "Toys" });
            context.SaveChanges();
            var repository = new CateroriesRepository(context);

            var categories = await repository.GetCategories();

            Assert.Equal(2, categories.Count());
        }
    }
}
