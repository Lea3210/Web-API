using AutoMapper;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Repositories.Models;
using Servicies;

namespace Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderServicies orderService;
        private readonly IMapper mapper;

        public OrderController(IOrderServicies orderService, IMapper mapper)
        {
            this.orderService = orderService;
            this.mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTO>> Get(int id)
        {
            Order order = await orderService.GetOrderById(id);
            if (order == null)
                return NotFound();
            return Ok(mapper.Map<OrderDTO>(order));
        }

        [HttpPost]
        public async Task<ActionResult<OrderDTO>> Post([FromBody] OrderPostDTO orderPost)
        {
            if (orderPost.Items == null || orderPost.Items.Count == 0)
                return BadRequest("the order has no items");
            if (orderPost.Items.Any(item => item.Quantity < 1))
                return BadRequest("quantity must be 1 or more");

            Order createdOrder = await orderService.AddOrder(mapper.Map<Order>(orderPost));
            if (createdOrder == null)
                return BadRequest("a product in the order does not exist");

            return CreatedAtAction(nameof(Get), new { id = createdOrder.Id }, mapper.Map<OrderDTO>(createdOrder));
        }
    }
}
