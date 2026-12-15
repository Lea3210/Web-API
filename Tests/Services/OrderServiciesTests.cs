using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Repositories;
using Repositories.Models;
using Servicies;

namespace Tests.Services
{
    public class OrderServiciesTests
    {
        private readonly Mock<IOrderRepository> orderRepository = new();
        private readonly Mock<IProductsRepository> productsRepository = new();
        private readonly OrderServicies service;

        public OrderServiciesTests()
        {
            service = new OrderServicies(orderRepository.Object, productsRepository.Object, NullLogger<OrderServicies>.Instance);
            productsRepository
                .Setup(repository => repository.GetProductsByIds(It.IsAny<IEnumerable<int>>()))
                .ReturnsAsync((IEnumerable<int> ids) => AllProducts.Where(product => ids.Contains(product.ProductId)).ToList());
            orderRepository
                .Setup(repository => repository.AddOrder(It.IsAny<Order>()))
                .ReturnsAsync((Order order) => order);
            orderRepository
                .Setup(repository => repository.GetOrderById(It.IsAny<int>()))
                .ReturnsAsync(new Order());
        }

        private static readonly List<Product> AllProducts =
        [
            new Product { ProductId = 1, Price = 10 },
            new Product { ProductId = 2, Price = 25 }
        ];

        [Fact]
        public async Task AddOrder_CalculatesSumFromDatabasePrices()
        {
            var order = new Order
            {
                UserId = 1,
                Sum = 1, // sent by the client - must be ignored
                OrderItems =
                [
                    new OrderItem { ProductId = 1, Quuantity = 3 },
                    new OrderItem { ProductId = 2, Quuantity = 2 }
                ]
            };

            await service.AddOrder(order);

            Assert.Equal(3 * 10 + 2 * 25, order.Sum);
        }

        [Fact]
        public async Task AddOrder_SetsDateToToday()
        {
            var order = new Order { OrderItems = [new OrderItem { ProductId = 1, Quuantity = 1 }] };

            await service.AddOrder(order);

            Assert.Equal(DateOnly.FromDateTime(DateTime.Now), order.Date);
        }

        [Fact]
        public async Task AddOrder_SavesAndReturnsTheReloadedOrder()
        {
            var reloadedOrder = new Order { Id = 7 };
            orderRepository.Setup(repository => repository.GetOrderById(It.IsAny<int>())).ReturnsAsync(reloadedOrder);
            var order = new Order { OrderItems = [new OrderItem { ProductId = 1, Quuantity = 1 }] };

            Order result = await service.AddOrder(order);

            Assert.Same(reloadedOrder, result);
            orderRepository.Verify(repository => repository.AddOrder(order), Times.Once);
        }

        [Fact]
        public async Task AddOrder_UnknownProduct_ReturnsNullAndDoesNotSave()
        {
            var order = new Order { OrderItems = [new OrderItem { ProductId = 99, Quuantity = 1 }] };

            Order result = await service.AddOrder(order);

            Assert.Null(result);
            orderRepository.Verify(repository => repository.AddOrder(It.IsAny<Order>()), Times.Never);
        }

        [Fact]
        public async Task GetOrderById_ReturnsRepositoryResult()
        {
            var order = new Order { Id = 5 };
            orderRepository.Setup(repository => repository.GetOrderById(5)).ReturnsAsync(order);

            Assert.Same(order, await service.GetOrderById(5));
        }

        [Fact]
        public async Task AddOrder_SameProductTwice_CountsBothLines()
        {
            var order = new Order
            {
                OrderItems =
                [
                    new OrderItem { ProductId = 1, Quuantity = 1 },
                    new OrderItem { ProductId = 1, Quuantity = 2 }
                ]
            };

            await service.AddOrder(order);

            Assert.Equal(30, order.Sum);
        }
    }
}
