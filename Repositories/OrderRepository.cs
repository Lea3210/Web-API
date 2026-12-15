using Microsoft.EntityFrameworkCore;
using Repositories.Models;

namespace Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ShopContext context;

        public OrderRepository(ShopContext context)
        {
            this.context = context;
        }

        public async Task<Order> AddOrder(Order order)
        {
            await context.Orders.AddAsync(order);
            await context.SaveChangesAsync();
            return order;
        }

        public async Task<Order> GetOrderById(int id)
        {
            return await context.Orders
                .Include(order => order.User)
                .Include(order => order.OrderItems).ThenInclude(item => item.Product)
                .FirstOrDefaultAsync(order => order.Id == id);
        }
    }
}
