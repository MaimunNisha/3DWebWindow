using Microsoft.AspNetCore.Mvc;

namespace _3DWebWindow.Controllers.Api
{
    [Route("api/auth")]
    [ApiController]
    public class AuthApiController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest req)
        {
            if (req.Username == "admin" && req.Password == "Admin123")
            {
                HttpContext.Session.SetString("IsLoggedIn", "true");
                HttpContext.Session.SetString("Username", req.Username);
                return Ok(new { success = true, username = req.Username });
            }
            return Unauthorized(new { success = false, message = "Invalid Username or Password!" });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok(new { success = true });
        }

        [HttpGet("check")]
        public IActionResult CheckSession()
        {
            var isLoggedIn = HttpContext.Session.GetString("IsLoggedIn") == "true";
            return Ok(new { isLoggedIn, username = HttpContext.Session.GetString("Username") });
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}