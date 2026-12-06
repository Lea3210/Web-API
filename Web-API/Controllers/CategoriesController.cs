using AutoMapper;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Repositories.Models;
using Servicies;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase

    {
        ICategoriesServicies categoriesServicies;
        IMapper mapper;

        public CategoriesController(ICategoriesServicies categoriesServicies, IMapper mapper)
        {
            this.categoriesServicies = categoriesServicies;
            this.mapper = mapper;
        }


        // GET: api/<CategoriesController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> Get()
        {
            IEnumerable<Category> categories = await categoriesServicies.GetCategory();
            //var dtos= categories.Select(category => new CategoryDTO
            //(category.Name)
            //).ToList();
            var dtos = mapper.Map<IEnumerable<Category>, IEnumerable<CategoryDTO>>(categories);
            if (dtos  == null)
                return NotFound();
            return Ok(dtos);


        }

    }
}
