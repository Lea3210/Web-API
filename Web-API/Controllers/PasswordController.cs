using Microsoft.AspNetCore.Mvc;
using Servicies;

namespace Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordController : ControllerBase
    {
        private readonly IUserService userService;

        public PasswordController(IUserService userService)
        {
            this.userService = userService;
        }

        // Returns the password strength score, from 0 (weak) to 4 (strong).
        [HttpPost]
        public ActionResult<int> Post([FromBody] string password)
        {
            return Ok(userService.CheckPassword(password));
        }
    }
}
