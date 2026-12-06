using Repositories.Models;

namespace Servicies
{
    public interface IOrderServicies
    {
        Task<Order> AddOrder(Order order);
        Task<Order> GetOrderById(int id);
    }
}