using Microsoft.AspNetCore.Mvc;
using Servicies;
using Repositories.Models;
using System.Text.Json;
using Web_API;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        IUserService serv;

        public UsersController(IUserService UserService)
        {
            serv = UserService;
        }


        // UserService serv=new UserService();

        // GET: api/<Users>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<Users>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> Get(int id)
        {
            return  Ok(serv.GetUserById(id));
        }

       

        // POST api/<Users>
        [HttpPost]
        public async Task<ActionResult<User>> Post([FromBody] User user)
        {
            var user_ = await serv.AddUser(user);
            return CreatedAtAction(nameof(Get), new { id = user.Id },user_);
        }



        [HttpPost("login")]
        public async Task<ActionResult<User>> Login([FromBody] Entities.LoginUser loginUser)
        {
  
            User user =await serv.LoginUser(loginUser);
            if(user != null) 
                return  Ok(user);
            return NotFound();
 
        }


        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] User user2)
        {
          serv.UpdateUserById(id,user2);
        }

        // DELETE api/<Users>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
