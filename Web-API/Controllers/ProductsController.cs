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
    public class ProductsController : ControllerBase
    {
        IProductsServicies productsServicies;
        IMapper mapper;

        public ProductsController(IProductsServicies productsServicies, IMapper mapper)
        {
            this.productsServicies = productsServicies;
            this.mapper = mapper;
        }

        // GET: api/<ProductsController>
        [HttpGet]
        public async Task<ActionResult<(List<ProductDTO> Items, int TotalCount)>> Get(int position, int skip, string? desc, int?[] categoryids, int minprice, int maxprice)
        {
           ( List<Product> items,int totalcount) products = await productsServicies.GetProducts(position, skip, desc, categoryids, minprice, maxprice);
            //var dtos = products.items.Select(product => new ProductDTO
            //(product.Name,
            //product.Price,
            //product.Image,
            //product.Description

            //)
            //).ToList();
            var dtos = mapper.Map<IEnumerable<Product>, IEnumerable<ProductDTO>>(products.items);

            if (dtos == null)
                return NotFound();
            return Ok(dtos);

            //return await productsServicies.GetProducts(position, skip, desc, categoryids, minprice, maxprice);
        }


    }
}
