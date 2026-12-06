using Microsoft.EntityFrameworkCore;
using Repositories;
using Repositories.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Servicies
{
    public class OrderServicies : IOrderServicies
    {
        IOrderRepository orderRepository;

        public OrderServicies(IOrderRepository orderRepository)
        {
            this.orderRepository = orderRepository;
        }
        public async Task<Order> AddOrder(Order order)
        {
            return await orderRepository.AddOrder(order);
        }

        public async Task<Order> GetOrderById(int id)
        {
            return await orderRepository.GetOrderById(id);
        }


    }
}
