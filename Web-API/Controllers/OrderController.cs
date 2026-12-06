using AutoMapper;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Repositories;
using Repositories.Models;
using Servicies;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        IOrderServicies orderServicies;
        IMapper mapper;

        public OrderController(IOrderServicies orderServicies, IMapper mapper)
        {
            this.orderServicies = orderServicies;
            this.mapper = mapper;
        }

        // GET api/<OrderController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTOGet>> Get(int id)
        {
            var order= await orderServicies.GetOrderById(id);
            var dtos = mapper.Map<Order, OrderDTOGet>(order);

            return Ok(dtos);
        }

        // POST api/<OrderController>
        [HttpPost]
        public async Task<ActionResult<OrderDTOPost>> Post([FromBody] Order order)
        {
          

            var _order = await orderServicies.AddOrder(order);
            var dtos = mapper.Map<Order,OrderDTOPost>(_order);
            return CreatedAtAction(nameof(Get), new { id = order.Id }, _order);
        }

    }
}
