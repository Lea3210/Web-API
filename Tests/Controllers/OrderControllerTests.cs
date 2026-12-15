using DTOs;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Repositories.Models;
using Servicies;
using Web_API.Controllers;

namespace Tests.Controllers
{
    public class OrderControllerTests
    {
        private readonly Mock<IOrderServicies> orderService = new();
        private readonly OrderController controller;

        public OrderControllerTests()
        {
            controller = new OrderController(orderService.Object, TestMapper.Create());
        }

        private static Order SavedOrder() => new()
        {
            Id = 5,
            Sum = 60,
            User = new User { FirstName = "Dina" },
            OrderItems = [new OrderItem { Quuantity = 2, Product = new Product { Name = "Ball", Price = 30 } }]
        };

        [Fact]
        public async Task Get_ExistingOrder_ReturnsOkWithOrderDTO()
        {
            orderService.Setup(service => service.GetOrderById(5)).ReturnsAsync(SavedOrder());

            var result = await controller.Get(5);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var dto = Assert.IsType<OrderDTO>(ok.Value);
            Assert.Equal("Dina", dto.UserName);
        }

        [Fact]
        public async Task Get_UnknownOrder_ReturnsNotFound()
        {
            orderService.Setup(service => service.GetOrderById(99)).ReturnsAsync((Order)null!);

            var result = await controller.Get(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Post_NoItems_ReturnsBadRequest()
        {
            var result = await controller.Post(new OrderPostDTO(1, []));

            Assert.IsType<BadRequestObjectResult>(result.Result);
            orderService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Post_ZeroQuantity_ReturnsBadRequest()
        {
            var result = await controller.Post(new OrderPostDTO(1, [new OrderItemPostDTO(1, 0)]));

            Assert.IsType<BadRequestObjectResult>(result.Result);
            orderService.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Post_UnknownProduct_ReturnsBadRequest()
        {
            orderService.Setup(service => service.AddOrder(It.IsAny<Order>())).ReturnsAsync((Order)null!);

            var result = await controller.Post(new OrderPostDTO(1, [new OrderItemPostDTO(99, 1)]));

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task Post_ValidOrder_ReturnsCreatedWithOrderDTO()
        {
            orderService.Setup(service => service.AddOrder(It.IsAny<Order>())).ReturnsAsync(SavedOrder());

            var result = await controller.Post(new OrderPostDTO(1, [new OrderItemPostDTO(1, 2)]));

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(5, created.RouteValues!["id"]);
            var dto = Assert.IsType<OrderDTO>(created.Value);
            Assert.Equal(60, dto.Sum);
        }
    }
}
