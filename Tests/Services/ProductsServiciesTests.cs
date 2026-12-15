using Moq;
using Repositories;
using Repositories.Models;
using Servicies;

namespace Tests.Services
{
    public class ProductsServiciesTests
    {
        [Fact]
        public async Task GetProducts_PassesFiltersToRepositoryAndReturnsItsResult()
        {
            var productsRepository = new Mock<IProductsRepository>();
            var products = new List<Product> { new Product { ProductId = 1 } };
            int?[] categoryIds = [1, 2];
            productsRepository
                .Setup(repository => repository.GetProducts(2, 5, "book", categoryIds, 10, 50))
                .ReturnsAsync((products, 6));
            var service = new ProductsServicies(productsRepository.Object);

            var (items, totalCount) = await service.GetProducts(2, 5, "book", categoryIds, 10, 50);

            Assert.Same(products, items);
            Assert.Equal(6, totalCount);
        }
    }
}
