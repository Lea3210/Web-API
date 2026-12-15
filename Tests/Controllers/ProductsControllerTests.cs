using DTOs;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Repositories.Models;
using Servicies;
using Web_API.Controllers;

namespace Tests.Controllers
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductsServicies> productsService = new();
        private readonly ProductsController controller;

        public ProductsControllerTests()
        {
            controller = new ProductsController(productsService.Object, TestMapper.Create());
        }

        [Theory]
        [InlineData(0, 10)]
        [InlineData(1, 0)]
        [InlineData(-1, 10)]
        public async Task Get_InvalidPaging_ReturnsBadRequestWithoutCallingService(int position, int skip)
        {
            var result = await controller.Get(null, [], null, null, position, skip);

            Assert.IsType<BadRequestObjectResult>(result.Result);
            productsService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Get_ReturnsPagedResultWithItemsAndTotalCount()
        {
            var products = new List<Product> { new() { ProductId = 1, Name = "Ball", Price = 30 } };
            productsService
                .Setup(service => service.GetProducts(1, 10, null, It.IsAny<int?[]>(), null, null))
                .ReturnsAsync((products, 25));

            var result = await controller.Get(null, [], null, null);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var page = Assert.IsType<PagedResultDTO<ProductDTO>>(ok.Value);
            Assert.Equal(25, page.TotalCount);
            Assert.Equal(1, Assert.Single(page.Items).ProductId);
        }
    }
}
