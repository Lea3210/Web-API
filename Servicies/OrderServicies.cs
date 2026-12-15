using Microsoft.Extensions.Logging;
using Repositories;
using Repositories.Models;

namespace Servicies
{
    public class OrderServicies : IOrderServicies
    {
        private readonly IOrderRepository orderRepository;
        private readonly IProductsRepository productsRepository;
        private readonly ILogger<OrderServicies> logger;

        public OrderServicies(IOrderRepository orderRepository, IProductsRepository productsRepository, ILogger<OrderServicies> logger)
        {
            this.orderRepository = orderRepository;
            this.productsRepository = productsRepository;
            this.logger = logger;
        }

        // Sets the date and calculates the sum from the products' prices in the database.
        // Returns null if a product in the order does not exist.
        public async Task<Order> AddOrder(Order order)
        {
            var productIds = order.OrderItems.Select(item => item.ProductId ?? 0).Distinct().ToList();
            var products = await productsRepository.GetProductsByIds(productIds);
            if (products.Count != productIds.Count)
            {
                logger.LogWarning("Order of user {UserId} rejected: unknown product in {ProductIds}", order.UserId, productIds);
                return null;
            }

            var prices = products.ToDictionary(product => product.ProductId, product => product.Price);
            order.Sum = order.OrderItems.Sum(item => prices[item.ProductId ?? 0] * (item.Quuantity ?? 0));
            order.Date = DateOnly.FromDateTime(DateTime.Now);

            await orderRepository.AddOrder(order);
            logger.LogInformation("Order {OrderId} created for user {UserId}, sum {Sum}", order.Id, order.UserId, order.Sum);
            return await orderRepository.GetOrderById(order.Id);
        }

        public async Task<Order> GetOrderById(int id)
        {
            return await orderRepository.GetOrderById(id);
        }
    }
}
