using AutoMapper;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Servicies;

namespace Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private const int DefaultPageSize = 10;

        private readonly IProductsServicies productsService;
        private readonly IMapper mapper;

        public ProductsController(IProductsServicies productsService, IMapper mapper)
        {
            this.productsService = productsService;
            this.mapper = mapper;
        }

        // position is the page number (from 1), skip is the page size.
        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<ProductDTO>>> Get(string? desc, [FromQuery] int?[] categoryids, int? minprice, int? maxprice, int position = 1, int skip = DefaultPageSize)
        {
            if (position < 1 || skip < 1)
                return BadRequest("position and skip must be 1 or more");

            var (products, totalCount) = await productsService.GetProducts(position, skip, desc, categoryids, minprice, maxprice);
            var productDtos = mapper.Map<IEnumerable<ProductDTO>>(products);
            return Ok(new PagedResultDTO<ProductDTO>(productDtos, totalCount));
        }
    }
}
