using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Repositories.Models;
using Servicies;

namespace Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService userService;
        private readonly IMapper mapper;

        public UsersController(IUserService userService, IMapper mapper)
        {
            this.userService = userService;
            this.mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTO>> Get(int id)
        {
            User user = await userService.GetUserById(id);
            if (user == null)
                return NotFound();
            return Ok(mapper.Map<UserDTO>(user));
        }

        //The assignment asks controller actions to use DTOs (for example UserDto), not the entity User
        [HttpPost]
        public async Task<ActionResult<UserDTO>> Post([FromBody] User user)
        {
            try
            {
                User createdUser = await userService.AddUser(user);
                return CreatedAtAction(nameof(Get), new { id = createdUser.Id }, mapper.Map<UserDTO>(createdUser));
            }
            catch (WeakPasswordException exception)
            {
                return BadRequest(exception.Message);
            }
        }

        //The assignment asks controller actions to use DTOs (for example LoginUserDto), not the plain model LoginUser
        [HttpPost("login")]
        public async Task<ActionResult<UserDTO>> Login([FromBody] LoginUser loginUser)
        {
            User user = await userService.LoginUser(loginUser);
            if (user == null)
                return NotFound();
            return Ok(mapper.Map<UserDTO>(user));
        }

        // An empty password keeps the current one.
        [HttpPut("{id}")]
        public async Task<ActionResult<UserDTO>> Put(int id, [FromBody] User user)
        {
            try
            {
                User updatedUser = await userService.UpdateUserById(id, user);
                if (updatedUser == null)
                    return NotFound();
                return Ok(mapper.Map<UserDTO>(updatedUser));
            }
            catch (WeakPasswordException exception)
            {
                return BadRequest(exception.Message);
            }
        }
    }
}
