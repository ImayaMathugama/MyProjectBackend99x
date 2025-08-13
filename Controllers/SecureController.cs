using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MyBackendApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SecureController : ControllerBase
    {
        // Any authenticated user can access this
        [Authorize]
        [HttpGet("user-data")]
        public IActionResult UserData()
        {
            return Ok("Hello logged-in user!");
        }

        // Only users with 'admin' role can access this
        [Authorize(Roles = "admin")]
        [HttpGet("admin-data")]
        public IActionResult AdminData()
        {
            return Ok("Hello admin user!");
        }
    }
}
