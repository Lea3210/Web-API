using AutoMapper;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Repositories.Models;
using Servicies;

namespace Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoriesServicies categoriesService;
        private readonly IMapper mapper;

        public CategoriesController(ICategoriesServicies categoriesService, IMapper mapper)
        {
            this.categoriesService = categoriesService;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> Get()
        {
            IEnumerable<Category> categories = await categoriesService.GetCategories();
            return Ok(mapper.Map<IEnumerable<CategoryDTO>>(categories));
        }
    }
}
